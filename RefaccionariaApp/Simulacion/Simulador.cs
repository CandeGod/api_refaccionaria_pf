using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RefaccionariaApp.Simulacion
{
    public enum AccionPedido { Continuar, Domicilio, Sucursal }

    public interface ISimulador
    {
        SesionPedido Sesion(int id);
        Task Ejecutar(int id, AccionPedido accion, Destino? destino = null);
        Task Cancelar(int id);
    }

    public sealed class Simulador(TiendaApi api) : ISimulador
    {
        private sealed class Trabajo
        {
            public CancellationTokenSource Fuente { get; } = new();
            public TaskCompletionSource Fin { get; } =
                new(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        private readonly object puerta = new();
        private readonly Dictionary<int, Trabajo> activos = [];
        private readonly Dictionary<int, SesionPedido> sesiones = [];

        private readonly List<EtapaSimulacion> etapas =
            [new Recoleccion(), new Verificacion(), new Empaquetado()];

        public SesionPedido Sesion(int id)
        {
            lock (puerta)
            {
                if (!sesiones.TryGetValue(id, out var sesion))
                    sesiones[id] = sesion = new SesionPedido(id);

                return sesion;
            }
        }

        public async Task Ejecutar(int id, AccionPedido accion, Destino? destino = null)
        {
            var sesion = Sesion(id);
            var trabajo = new Trabajo();

            lock (puerta)
            {
                if (sesion.Cancelando || !activos.TryAdd(id, trabajo))
                {
                    trabajo.Fuente.Dispose();
                    return;
                }
            }

            sesion.Activa = true;
            sesion.Aviso = "";
            sesion.Cambiar();
            var ct = trabajo.Fuente.Token;

            IProgress<Avance> progreso = new Progress<Avance>(avance =>
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    lock (puerta)
                    {
                        if (ct.IsCancellationRequested || activos.GetValueOrDefault(id) != trabajo)
                            return;
                    }
                    sesion.Reportar(avance);
                }));

            try
            {
                await Task.Run(async () =>
                {
                    var detalle = await api.Detalle(id, ct);
                    var pedido = detalle.Pedido;

                    Task Mostrar(Cabecera c) => MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        if (!ct.IsCancellationRequested) sesion.Fijar(c);
                    });

                    await Mostrar(pedido);

                    if (accion == AccionPedido.Sucursal)
                    {
                        await Mostrar(await api.Recoger(id, ct));
                        return;
                    }

                    if (accion == AccionPedido.Domicilio)
                    {
                        if (destino is null) throw new ArgumentException("Elige un domicilio.");
                        pedido = await api.Despachar(id, destino, ct);
                        await Mostrar(pedido);
                    }

                    if (pedido.Estado == Estado.EN_CAMINO)
                    {
                        await new Envio().Ejecutar(detalle with { Pedido = pedido }, progreso, ct);
                        ct.ThrowIfCancellationRequested();
                        await Mostrar(await api.Entregar(id, ct));
                        return;
                    }

                    int inicio = pedido.Estado == Estado.PENDIENTE ? 0 :
                        etapas.FindIndex(e => e.EstadoEtapa == pedido.Estado);

                    if (inicio < 0)
                        throw new InvalidOperationException($"El pedido esta {pedido.Estado}.");

                    foreach (EtapaSimulacion etapa in etapas.Skip(inicio))
                    {
                        ct.ThrowIfCancellationRequested();

                        if (pedido.Estado != etapa.EstadoEtapa)
                            pedido = await api.Preparar(id, etapa.EstadoEtapa, ct);

                        await Mostrar(pedido);
                        await etapa.Ejecutar(detalle, progreso, ct);
                    }

                    ct.ThrowIfCancellationRequested();
                    await Mostrar(await api.Preparar(id, Estado.LISTO, ct));
                }, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                
            }
            catch (Exception e)
            {
                await Recuperar(sesion, e);
            }
            finally
            {
                lock (puerta) activos.Remove(id);
                sesion.Activa = false;
                sesion.Cambiar();
                trabajo.Fin.TrySetResult();
                trabajo.Fuente.Dispose();
            }
        }

        public async Task Cancelar(int id)
        {
            var sesion = Sesion(id);
            if (sesion.Cancelando) return;

            sesion.Cancelando = true;
            sesion.Aviso = "";
            sesion.Cambiar();

            try
            {
                Trabajo? trabajo;
                lock (puerta) activos.TryGetValue(id, out trabajo);

                if (trabajo is not null)
                {
                    trabajo.Fuente.Cancel();
                    await trabajo.Fin.Task;
                }
                sesion.Fijar(await api.Cancelar(id));
                sesion.Aviso = "";
            }
            catch (Exception e)
            {
                await Recuperar(sesion, e);
            }
            finally
            {
                sesion.Cancelando = false;
                sesion.Cambiar();
            }
        }

        private async Task Recuperar(SesionPedido sesion, Exception error)
        {
            sesion.Aviso = error.Message;

            try { sesion.Fijar((await api.Detalle(sesion.Id)).Pedido); }
            catch (Exception) { sesion.Aviso += " Actualiza nuevamente."; }

            sesion.Cambiar();
        }
    }
}