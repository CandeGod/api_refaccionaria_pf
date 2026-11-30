

namespace RefaccionariaApp.Servicios
{
    public interface IRecursoApi<T> where T : class
    {
        Task<List<T>> Listar(string filtro = "", CancellationToken ct = default);

        Task<R> Enviar<R>(HttpMethod metodo, string sufijo, object? cuerpo = null,
        CancellationToken ct = default) where R : class;

        Task Borrar(int id);
    }

    public sealed class RecursoApi<T>(HttpClient http, string ruta) : IRecursoApi<T> where T : class
    {
        public Task<List<T>> Listar(string filtro = "", CancellationToken ct = default) =>
        Enviar<List<T>>(HttpMethod.Get, filtro, ct: ct);

        public async Task<R> Enviar<R>(HttpMethod metodo, string sufijo,
        object? cuerpo = null, CancellationToken ct = default) where R : class
        {
            string json = await Texto(metodo, sufijo, cuerpo, ct);

            return JsonSerializer.Deserialize(json, typeof(R), JsonTienda.Default) as R
            ?? throw new InvalidOperationException("La api envio los datos vacios");
        }

        public async Task Borrar(int id)
        {
            await Texto(HttpMethod.Delete, $"/{id}", null, default);
        }

        private async Task<string> Texto(HttpMethod metodo, string sufijo,
        object? cuerpo, CancellationToken ct)
        {
            using var peticion = new HttpRequestMessage(metodo, ruta + sufijo);
            if (cuerpo is not null)
            {
                string json = JsonSerializer.Serialize(cuerpo, cuerpo.GetType(), JsonTienda.Default);
                peticion.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            using var respuesta = await http.SendAsync(peticion, ct);
            string texto = await respuesta.Content.ReadAsStringAsync(ct);

            if (respuesta.IsSuccessStatusCode)
            {
                return texto;
            }

            string mensaje = $"HTTP {(int)respuesta.StatusCode}({respuesta.ReasonPhrase})";

            try
            {
                using var doc = JsonDocument.Parse(texto);
                if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty("detail", out var detalle) &&
                detalle.ValueKind == JsonValueKind.String)
                {
                    mensaje = detalle.GetString() ?? mensaje;
                }
            }
            catch (JsonException)
            {

            }
            throw new InvalidOperationException(mensaje);
        }
    }
}