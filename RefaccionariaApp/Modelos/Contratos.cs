using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RefaccionariaApp.Modelos
{
    public enum Estado
    {
        PENDIENTE, RECOLECCION, VERIFICACION, EMPAQUETADO,
        LISTO, EN_CAMINO, ENTREGADO, CANCELADO
    }

    public enum MetodoEntrega { SUCURSAL, DOMICILIO }

    public record Categoria(int IdCategoria, string Nombre)
    {
        public override string ToString() => Nombre;
    }

    public record Pieza(
        int IdRefaccion, int IdCategoria, string Categoria, string Codigo,
        string Nombre, string Marca, string? Descripcion, decimal Precio, int Existencias)
    {
        public string Titulo => $"{Codigo} · {Nombre}";
        public string Resumen =>
            $"{Categoria} · {Marca} · ${Precio:0.00} MXN · Stock {Existencias}";

        public override string ToString() => Titulo;
    }

    public record Ficha(
        int IdCategoria, string Codigo, string Nombre, string Marca,
        string? Descripcion, decimal Precio, int Existencias);

    public record Item(int IdRefaccion, int Cantidad);
    public record NuevoPedido(string NombreCliente, List<Item> Detalles);
    public record Paso(Estado Estado);

    public record Destino(string Domicilio, decimal Latitud, decimal Longitud)
    {
        public override string ToString() => Domicilio;
    }

    public record Cabecera(
        int IdPedido, string NombreCliente, DateTime FechaRegistro,
        Estado Estado, MetodoEntrega? MetodoEntrega, string? Domicilio,
        decimal? Latitud, decimal? Longitud, decimal? DistanciaKm,
        int? DuracionEnvioSegundos, DateTime? FechaCierre);

    public record Linea(
        int IdPedido, Estado Estado, int IdRefaccion, string Codigo,
        string Nombre, int Cantidad, decimal PrecioUnitario, decimal Subtotal)
    {
        public string Resumen => $"{Cantidad} × ${PrecioUnitario:0.00} = ${Subtotal:0.00}";
    }

    public record PedidoVista(Cabecera Pedido, List<Linea> Detalles, decimal Total);

    [JsonSourceGenerationOptions(
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        UseStringEnumConverter = true)]
    [JsonSerializable(typeof(List<Categoria>))]
    [JsonSerializable(typeof(List<Pieza>))]
    [JsonSerializable(typeof(List<Cabecera>))]
    [JsonSerializable(typeof(List<Destino>))]
    [JsonSerializable(typeof(Ficha))]
    [JsonSerializable(typeof(NuevoPedido))]
    [JsonSerializable(typeof(Paso))]
    [JsonSerializable(typeof(PedidoVista))]
    internal partial class JsonTienda : JsonSerializerContext { }
}