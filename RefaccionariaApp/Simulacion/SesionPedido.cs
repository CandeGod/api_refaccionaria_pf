using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RefaccionariaApp.Simulacion
{
    public class SesionPedido : Observable
    {
        public int Id { get; }
        public Cabecera? Pedido { get; private set; }
        public int Porcentaje { get; private set; }
        public int Restantes { get; private set; }
        public string Aviso { get; internal set; } = "";

        internal CancellationTokenSource? Fuente { get; set; }
        internal Task Tarea { get; set; } = Task.CompletedTask;
        internal bool Cancelando { get; set; }

        public bool Activa => Fuente != null;

        public SesionPedido(int id)
        {
            Id = id;
        }

        public double Fraccion => Porcentaje / 100.0;
        public string Titulo => $"#{Id} · {Pedido?.NombreCliente}";

        public string EstadoTexto => Pedido?.Estado switch
        {
            Estado.PENDIENTE => "Pendiente",
            Estado.RECOLECCION => "Recoleccion",
            Estado.VERIFICACION => "Verificacion",
            Estado.EMPAQUETADO => "Empaquetado",
            Estado.LISTO => "Listo para entregar",
            Estado.EN_CAMINO => "En camino",
            Estado.ENTREGADO => "Entregado",
            Estado.CANCELADO => "Cancelado",
            _ => ""
        };

        public bool PuedeElegir =>
            !Activa && !Cancelando && Pedido?.Estado == Estado.LISTO;

        public bool PuedeContinuar =>
            !Activa && !Cancelando && Pedido?.Estado is
                Estado.PENDIENTE or Estado.RECOLECCION or Estado.VERIFICACION
                or Estado.EMPAQUETADO or Estado.EN_CAMINO;

        public bool PuedeCancelar =>
            !Cancelando && Pedido != null &&
            Pedido.Estado is not (Estado.CANCELADO or Estado.ENTREGADO);

        public string EnvioTexto => Pedido?.MetodoEntrega == MetodoEntrega.DOMICILIO
            ? $"{Pedido.Domicilio} · {Pedido.DistanciaKm:0.000} km · {Pedido.DuracionEnvioSegundos} s"
            : "";

        public void DesdeLectura(Cabecera pedido)
        {
            if (Activa || Cancelando) return;

            if (Pedido != null && pedido.Estado <= Pedido.Estado) return;

            Fijar(pedido);
        }

        internal void Fijar(Cabecera pedido)
        {
            Pedido = pedido;

            Porcentaje = pedido.Estado switch
            {
                Estado.RECOLECCION => 1,
                Estado.VERIFICACION => 41,
                Estado.EMPAQUETADO => 71,
                Estado.LISTO or Estado.ENTREGADO => 100,
                Estado.CANCELADO => Porcentaje,
                _ => 0
            };

            Restantes = pedido.Estado == Estado.EN_CAMINO
                ? pedido.DuracionEnvioSegundos ?? 0
                : 0;

            Cambiar();
        }

        internal void Reportar(Avance avance)
        {
            if (Pedido?.Estado != avance.Estado || avance.Porcentaje < Porcentaje)
                return;

            Porcentaje = avance.Porcentaje;
            Restantes = avance.Restantes;
            Cambiar();
        }

        internal void Cambiar() => Todo();
    }
}