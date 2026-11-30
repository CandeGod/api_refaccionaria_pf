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

    public class Simulador : ISimulador
    {
        private readonly TiendaApi api;
        private readonly Dictionary<int, SesionPedido> sesiones = new();

        private readonly List<EtapaSimulacion> etapas = new()
    {
        new Recoleccion(),
        new Verificacion(),
        new Empaquetado()
    };

        public Simulador(TiendaApi api)
        {
            this.api = api;
        }

        public SesionPedido Sesion(int id)
        {
            lock (sesiones)
            {
                if (!sesiones.TryGetValue(id, out var sesion))
                {
                    sesion = new SesionPedido(id);
                    sesiones.Add(id, sesion);
                }

                return sesion;
            }
        }

        public Task Ejecutar(int id, AccionPedido accion, Destino? destino = null)
        {
            var s = Sesion(id);

            if (s.Activa || s.Cancelando)
                return Task.CompletedTask;

            s.Fuente = new CancellationTokenSource();
            s.Aviso = "";
            s.Cambiar();

            s.Tarea = Procesar(s, accion, destino, s.Fuente.Token);
            return s.Tarea;
        }

        private async Task Procesar(
            SesionPedido s,
            AccionPedido accion,
            Destino? destino,
            CancellationToken token)
        {
            IProgress<Avance> progreso = new Progress<Avance>(avance =>
            {
                if (!token.IsCancellationRequested && s.Fuente?.Token == token)
                    s.Reportar(avance);
            });

            try
            {
                var detalle = await api.Detalle(s.Id, token);
                var pedido = detalle.Pedido;
                s.Fijar(pedido);

                if (accion == AccionPedido.Sucursal)
                {
                    s.Fijar(await api.Recoger(s.Id, token));
                    return;
                }

                if (accion == AccionPedido.Domicilio)
                {
                    if (destino == null)
                        throw new ArgumentException("Selecciona un domicilio.");

                    pedido = await api.Despachar(s.Id, destino, token);
                }

                if (pedido.Estado == Estado.EN_CAMINO)
                {
                    await Animar(new Envio(), pedido, detalle, progreso, token);

                    token.ThrowIfCancellationRequested();
                    s.Fijar(await api.Entregar(s.Id, token));
                    return;
                }

                if (pedido.Estado >= Estado.LISTO) return;

                foreach (EtapaSimulacion etapa in etapas)
                {
                    if (etapa.EstadoEtapa < pedido.Estado) continue;

                    if (etapa.EstadoEtapa != pedido.Estado)
                        pedido = await api.Preparar(s.Id, etapa.EstadoEtapa, token);

                    await Animar(etapa, pedido, detalle, progreso, token);
                }

                token.ThrowIfCancellationRequested();
                s.Fijar(await api.Preparar(s.Id, Estado.LISTO, token));
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                
            }
            catch (Exception e)
            {
                await MostrarError(s, e);
            }
            finally
            {
                s.Fuente?.Dispose();
                s.Fuente = null;
                s.Cambiar();
            }
        }

        private Task Animar(
            EtapaSimulacion etapa,
            Cabecera pedido,
            PedidoVista detalle,
            IProgress<Avance> progreso,
            CancellationToken token)
        {
            return Task.Run(async () =>
            {
                var s = Sesion(pedido.IdPedido);

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    token.ThrowIfCancellationRequested();
                    s.Fijar(pedido);
                });

                var datos = new PedidoVista(pedido, detalle.Detalles, detalle.Total);
                await etapa.Ejecutar(datos, progreso, token);
            }, token);
        }

        public async Task Cancelar(int id)
        {
            var s = Sesion(id);
            if (s.Cancelando) return;

            s.Cancelando = true;
            s.Aviso = "";
            s.Cambiar();

            try
            {
                s.Fuente?.Cancel();                 
                await s.Tarea;                      
                s.Fijar(await api.Cancelar(id));    
            }
            catch (Exception e)
            {
                await MostrarError(s, e);
            }
            finally
            {
                s.Cancelando = false;
                s.Cambiar();
            }
        }

        private async Task MostrarError(SesionPedido s, Exception e)
        {
            s.Aviso = e.Message;

            try
            {
                var detalle = await api.Detalle(s.Id);
                s.Fijar(detalle.Pedido);
            }
            catch (Exception)
            {
                s.Aviso += " Actualiza nuevamente.";
            }
        }
    }
}