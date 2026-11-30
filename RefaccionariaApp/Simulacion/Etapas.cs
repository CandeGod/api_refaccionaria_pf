using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RefaccionariaApp.Simulacion
{

    public record Avance(Estado Estado, int Porcentaje, int Restantes);
    public abstract class EtapaSimulacion
    {
        public Estado EstadoEtapa { get; }

        private readonly int inicio;
        private readonly int fin;

        protected EtapaSimulacion(Estado estado, int inicio, int fin)
        {
            EstadoEtapa = Estado.LISTO;
            this.inicio = inicio;
            this.fin = fin;
        }

        public abstract int Duracion(PedidoVista pedido);

        public async Task Ejecutar(
            PedidoVista pedido,
            IProgress<Avance> progreso,
            CancellationToken token
        )
        {
            int segundos = Duracion(pedido);

            if (segundos < 0)
            {
                throw new InvalidOperationException("La duracion del envio no es valixa");
            }

            for (int segundo = 0; segundo < segundos; segundo++)
            {
                token.ThrowIfCancellationRequested();

                double fraccion = (double)segundo / segundos;
                int porcentaje = inicio + (int)((fin - inicio) * fraccion);

                progreso.Report(new Avance(EstadoEtapa, porcentaje, segundos - segundo));
                await Task.Delay(1000, token);
            }

            token.ThrowIfCancellationRequested();
            progreso.Report(new Avance(EstadoEtapa, fin, 0));
        }
    }

    public class Recoleccion : EtapaSimulacion
    {

        public Recoleccion() : base(Estado.RECOLECCION, 1, 40) { }
        public override int Duracion(PedidoVista pedido) =>
            (int)Math.Clamp(pedido.Detalles.Sum(linea => (long)linea.Cantidad), 2, 8);

    }

    public class Verificacion : EtapaSimulacion
    {
        public Verificacion() : base(Estado.VERIFICACION, 41, 70) { }

        public override int Duracion(PedidoVista p) =>
        2 * Math.Clamp(p.Detalles.Count, 1, 3);
    }

    public class Empaquetado : EtapaSimulacion
    {
        public Empaquetado() : base(Estado.EMPAQUETADO, 71, 99) { }

        public override int Duracion(PedidoVista p) =>
            p.Detalles.Sum(linea => (long)linea.Cantidad) > 4 ? 5 : 3;
    }

    public class Envio : EtapaSimulacion
    {
        public Envio() : base(Estado.EN_CAMINO, 0, 99) { }

        public override int Duracion(PedidoVista p) =>
            p.Pedido.DuracionEnvioSegundos
            ?? throw new InvalidOperationException("Falta la duracion del envio");
    }
}