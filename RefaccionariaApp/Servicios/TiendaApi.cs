namespace RefaccionariaApp.Servicios
{
    public sealed class TiendaApi(HttpClient http)
    {
        private readonly IRecursoApi<Categoria> categorias = new RecursoApi<Categoria>(http, "categorias");

        private readonly IRecursoApi<Pieza> piezas = new RecursoApi<Pieza>(http, "refacciones");

        private readonly IRecursoApi<Cabecera> pedidos = new RecursoApi<Cabecera>(http, "pedidos");

        private readonly IRecursoApi<Destino> lugares = new RecursoApi<Destino>(http, "ubicaciones");

        public Task<List<Categoria>> Categorias() => categorias.Listar();

        public Task<List<Pieza>> Catalogo(string texto = "", int categoria = 0)
        {
            string filtro = "?texto=" + Uri.EscapeDataString(texto.Trim());
            if (categoria > 0) filtro += $"&idCategoria={categoria}";
            return piezas.Listar(filtro);
        }

        public Task<Pieza> Guardar(int? id, int stockOriginal, Ficha ficha) =>
        id is null
        ? piezas.Enviar<Pieza>(HttpMethod.Post, "", ficha)
        : piezas.Enviar<Pieza>(HttpMethod.Put,
        $"/{id}?existenciasEsperadas={stockOriginal}", ficha);

        public Task Borrar(int id) => piezas.Borrar(id);

        public Task<List<Cabecera>> Pedidos() => pedidos.Listar();

        public Task<PedidoVista> Detalle(int id, CancellationToken ct = default) =>
        pedidos.Enviar<PedidoVista>(HttpMethod.Get, $"/{id}", ct: ct);

        public Task<PedidoVista> Crear(NuevoPedido datos) =>
            pedidos.Enviar<PedidoVista>(HttpMethod.Post, "", datos);

        public Task<List<Destino>> BuscarDestino(string texto) =>
            lugares.Listar("?texto=" + Uri.EscapeDataString(texto.Trim()));

        public Task<Cabecera> Preparar(int id, Estado estado, CancellationToken ct) =>
            pedidos.Enviar<Cabecera>(HttpMethod.Put, $"/{id}/preparacion", new Paso(estado), ct);

        public Task<Cabecera> Despachar(int id, Destino destino, CancellationToken ct) =>
            pedidos.Enviar<Cabecera>(HttpMethod.Put, $"/{id}/domicilio", destino, ct);

        public Task<Cabecera> Recoger(int id, CancellationToken ct) =>
            pedidos.Enviar<Cabecera>(HttpMethod.Put, $"/{id}/sucursal", ct: ct);

        public Task<Cabecera> Entregar(int id, CancellationToken ct) =>
            pedidos.Enviar<Cabecera>(HttpMethod.Put, $"/{id}/entrega", ct: ct);

        public Task<Cabecera> Cancelar(int id) =>
            pedidos.Enviar<Cabecera>(HttpMethod.Put, $"/{id}/cancelacion");
    }
}