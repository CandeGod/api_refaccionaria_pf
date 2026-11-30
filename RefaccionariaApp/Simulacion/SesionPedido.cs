using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RefaccionariaApp.Simulacion
{
    public sealed class SesionPedido(int id) : Observable
{
    public int Id { get; } = id;
    public Cabecera? Pedido { get; private set; }
    public int Porcentaje { get; private set; }
    public int Restantes { get; private set; }

    public double Fraccion => Porcentaje / 100.0;
    public string Titulo => $"#{Id} · {Pedido?.NombreCliente}";
    public string Aviso { get; internal set; } = "";
    public bool Activa { get; internal set; }
    public bool Cancelando { get; internal set; }

    public string EstadoTexto => Pedido?.Estado switch
    {
        Estado.PENDIENTE => "Pendiente",
        Estado.RECOLECCION => "Recoleccion de refacciones",
        Estado.VERIFICACION => "verificacion de productos",
        Estado.EMPAQUETADO => "Empaquetado",
        Estado.LISTO => "Listo para entregar",
        Estado.EN_CAMINO => "En camino",
        Estado.ENTREGADO => "Entregado",
        Estado.CANCELADO => "Cancelado",
        _ => ""
    };

    public bool PuedeContinuar => !Activa && !Cancelando && Pedido?.Estado is
        Estado.PENDIENTE or Estado.RECOLECCION or Estado.VERIFICACION
        or Estado.EMPAQUETADO or Estado.EN_CAMINO;

    public bool PuedeElegir =>
        !Activa && !Cancelando && Pedido?.Estado == Estado.LISTO;

    public bool PuedeCancelar => !Cancelando && Pedido is not null
        && Pedido.Estado is not (Estado.CANCELADO or Estado.ENTREGADO);

    public string EnvioTexto => Pedido?.MetodoEntrega == MetodoEntrega.DOMICILIO
        ? $"{Pedido.Domicilio}\n{Pedido.DistanciaKm:0.000} km · {Pedido.DuracionEnvioSegundos} s de simulacion"
        : "";

    private static long reloj;
    private long revision;

    public static long Marca() => Interlocked.Read(ref reloj);

    public void DesdeLectura(Cabecera p, long marca)
    {
        // Una consulta anterior no debe hacer retroceder una simulación.
        if (!Activa && !Cancelando && revision <= marca) Fijar(p);
    }

    internal void Fijar(Cabecera p)
    {
        Pedido = p;
        Porcentaje = p.Estado switch
        {
            Estado.RECOLECCION => 1,
            Estado.VERIFICACION => 41,
            Estado.EMPAQUETADO => 71,
            Estado.LISTO or Estado.ENTREGADO => 100,
            Estado.CANCELADO => Porcentaje,
            _ => 0
        };
        Restantes = p.Estado == Estado.EN_CAMINO ? p.DuracionEnvioSegundos ?? 0 : 0;
        Cambiar();
    }

    internal void Reportar(Avance a)
    {
        if (Pedido?.Estado != a.Estado || a.Porcentaje < Porcentaje) return;
        Porcentaje = a.Porcentaje;
        Restantes = a.Restantes;
        Cambiar();
    }

    internal void Cambiar()
    {
        revision = Interlocked.Increment(ref reloj);
        Todo();
    }
}
}