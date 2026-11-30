using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace RefaccionariaApp.Simulacion
{

    public record Avance(Estado Estado, int Porcentaje, int Restantes);

    public abstract class EtapaSimulacion(Estado estado, int inicio, int fin)
    {
        public Estado EstadoEtapa { get; } = estado;
        public abstract int Duracion(PedidoVista pedido);

        public async Task Ejecutar(PedidoVista pedido, IProgress<Avance> progreso,
                                   CancellationToken ct)
        {
            int segundos = Duracion(pedido);
            if (segundos < 0) throw new InvalidOperationException("duracion invalida.");

            var reloj = Stopwatch.StartNew();

            while (reloj.Elapsed.TotalSeconds < segundos)
            {
                ct.ThrowIfCancellationRequested();

                double t = reloj.Elapsed.TotalSeconds;
                int porcentaje = inicio + (int)((fin - inicio) * Math.Min(t / segundos, 1));
                int restantes = Math.Max(0, (int)Math.Ceiling(segundos - t));

                progreso.Report(new(EstadoEtapa, porcentaje, restantes));

                double espera = Math.Clamp(segundos - t, 0.001, 0.2);
                await Task.Delay(TimeSpan.FromSeconds(espera), ct).ConfigureAwait(false);
            }

            ct.ThrowIfCancellationRequested();
            progreso.Report(new(EstadoEtapa, fin, 0));
        }
    }

    public sealed class Recoleccion() : EtapaSimulacion(Estado.RECOLECCION, 1, 40)
    {
        public override int Duracion(PedidoVista p) =>
            (int)Math.Clamp(p.Detalles.Sum(l => (long)l.Cantidad), 2L, 8L);
    }

    public sealed class Verificacion() : EtapaSimulacion(Estado.VERIFICACION, 41, 70)
    {
        public override int Duracion(PedidoVista p) =>
            2 * Math.Clamp(p.Detalles.Count, 1, 3);
    }

    public sealed class Empaquetado() : EtapaSimulacion(Estado.EMPAQUETADO, 71, 99)
    {
        public override int Duracion(PedidoVista p) =>
            p.Detalles.Sum(l => (long)l.Cantidad) > 4 ? 5 : 3;
    }

    public sealed class Envio() : EtapaSimulacion(Estado.EN_CAMINO, 0, 99)
    {
        public override int Duracion(PedidoVista p) =>
            p.Pedido.DuracionEnvioSegundos
            ?? throw new InvalidOperationException("La API no delvio la duracion del envio.");
    }
}