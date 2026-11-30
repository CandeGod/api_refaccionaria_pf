using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace RefaccionariaApp.ViewModels
{
    public sealed class Formulario
    {
        public int? Id { get; init; }
        public int StockOriginal { get; init; }
        public Categoria? Categoria { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Marca { get; set; } = "";
        public string? Descripcion { get; set; }
        public string Precio { get; set; } = "";
        public string Stock { get; set; } = "0";

        public Ficha Validar()
        {
            if (Categoria is null || string.IsNullOrWhiteSpace(Codigo) ||
                string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Marca))
                throw new ArgumentException("Completa los datos");

            string importe = (Precio ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(importe, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out var precio) ||
                precio < 0 || decimal.Round(precio, 2) != precio)
                throw new ArgumentException("debe de ser mayor a 0");

            if (!int.TryParse(Stock, out int stock) || stock < 0)
                throw new ArgumentException("Las existencias deben de ser mayor a 0");

            return new(Categoria.IdCategoria, Codigo.Trim(), Nombre.Trim(),
                Marca.Trim(), Descripcion, precio, stock);
        }
    }

    public sealed class CatalogoVM : ViewModelBase
    {
        private readonly TiendaApi api;
        private Pieza? seleccion;

        public ObservableCollection<Pieza> Piezas { get; } = [];
        public ObservableCollection<Categoria> Categorias { get; } = [];
        public ObservableCollection<Categoria> Filtros { get; } = [];
        public Categoria? Filtro { get; set; }
        public string Texto { get; set; } = "";
        public Formulario Form { get; private set; } = new();

        public Pieza? Seleccion
        {
            get => seleccion;
            set
            {
                seleccion = value;
                if (value is { } p)
                {
                    Form = new Formulario
                    {
                        Id = p.IdRefaccion,
                        StockOriginal = p.Existencias,
                        Categoria = Categorias.FirstOrDefault(c => c.IdCategoria == p.IdCategoria),
                        Codigo = p.Codigo,
                        Nombre = p.Nombre,
                        Marca = p.Marca,
                        Descripcion = p.Descripcion,
                        Precio = p.Precio.ToString("0.00"),
                        Stock = p.Existencias.ToString()
                    };
                }
                Avisar();
                Avisar(nameof(Form));
            }
        }

        public ICommand Buscar { get; }
        public ICommand Nueva { get; }
        public ICommand Guardar { get; }
        public ICommand Eliminar { get; }

        public CatalogoVM(TiendaApi api)
        {
            this.api = api;
            Buscar = Orden(Cargar);
            Nueva = new Command(Limpiar);

            Guardar = Orden(async () =>
            {
                var pieza = await api.Guardar(Form.Id, Form.StockOriginal, Form.Validar());
                Limpiar();
                await Cargar();
                Mensaje = $"Se guardo {pieza.Codigo}.";
            });

            Eliminar = Orden(async () =>
            {
                if (Form.Id is not int id) throw new ArgumentException("Selecciona una pieza.");

                bool confirmar = await Shell.Current.DisplayAlertAsync(
                    "Eliminar pieza", Form.Nombre, "Eliminar", "Volver");
                if (!confirmar) return;

                await api.Borrar(id);
                Limpiar();
                await Cargar();
                Mensaje = "Refaccion eliminada.";
            });
        }

        private void Limpiar()
        {
            Seleccion = null;
            Form = new() { Categoria = Categorias.FirstOrDefault() };
            Avisar(nameof(Form));
        }

        private async Task Cargar()
        {
            if (Categorias.Count == 0)
            {
                var cats = await api.Categorias();
                Llenar(Categorias, cats);
                Llenar(Filtros, new[] { new Categoria(0, "Todas") }.Concat(cats));
                Filtro = Filtros[0];
                Avisar(nameof(Filtro));
            }

            var lista = await api.Catalogo(Texto ?? "", Filtro?.IdCategoria ?? 0);
            Llenar(Piezas, lista);
            Limpiar();
        }
    }
}