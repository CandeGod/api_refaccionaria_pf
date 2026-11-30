using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RefaccionariaApp.ViewModels
{
    public sealed class LineaCarrito
    {
        public Pieza Pieza { get; }
        private int cantidad;

        public int Cantidad
        {
            get => cantidad;
            private set
            {
                if (value <= 0 || value > Pieza.Existencias)
                    throw new ArgumentException(
                        $"La cantidad de {Pieza.Codigo} debe estar entre 1 y {Pieza.Existencias}.");

                cantidad = value;
            }
        }

        public decimal Subtotal => Cantidad * Pieza.Precio;
        public string Resumen => $"{Cantidad} × ${Pieza.Precio:0.00} = ${Subtotal:0.00}";

        public LineaCarrito(Pieza pieza, int unidades)
        {
            Pieza = pieza;
            Cantidad = unidades;
        }
    }

    public sealed class NuevoPedidoVM : ViewModelBase
    {
        public ObservableCollection<Pieza> Piezas { get; } = [];
        public ObservableCollection<LineaCarrito> Carrito { get; } = [];

        private Pieza? pieza;
        public Pieza? Pieza
        {
            get => pieza;
            set { pieza = value; Avisar(); }
        }

        public LineaCarrito? LineaElegida { get; set; }
        public string Cliente { get; set; } = "";
        public string CantidadTexto { get; set; } = "1";
        public decimal Total => Carrito.Sum(l => l.Subtotal);

        public ICommand Cargar { get; }
        public ICommand Agregar { get; }
        public ICommand Quitar { get; }
        public ICommand Confirmar { get; }

        public NuevoPedidoVM(TiendaApi api)
        {
            Carrito.CollectionChanged += (_, _) => Avisar(nameof(Total));

            Cargar = Orden(async () => Llenar(Piezas, await api.Catalogo()));

            Agregar = Orden(() =>
            {
                var p = Pieza ?? throw new ArgumentException("Selecciona una refaccion.");

                if (!int.TryParse(CantidadTexto, out int n) || n <= 0)
                    throw new ArgumentException("Escribe una cantidad mayor que 0.");

                var previa = Carrito.FirstOrDefault(l => l.Pieza.IdRefaccion == p.IdRefaccion);
                var nueva = new LineaCarrito(p, checked((previa?.Cantidad ?? 0) + n));

                if (previa is null) Carrito.Add(nueva);
                else Carrito[Carrito.IndexOf(previa)] = nueva;

                return Task.CompletedTask;
            });

            Quitar = Orden(() =>
            {
                if (LineaElegida is not null) Carrito.Remove(LineaElegida);
                return Task.CompletedTask;
            });

            Confirmar = Orden(async () =>
            {
                if (string.IsNullOrWhiteSpace(Cliente) || Carrito.Count == 0)
                    throw new ArgumentException("Escribe el cliente y agrega al menos una pieza.");

                var items = Carrito.Select(l => new Item(l.Pieza.IdRefaccion, l.Cantidad)).ToList();
                var pedido = await api.Crear(new NuevoPedido(Cliente.Trim(), items));

                Carrito.Clear();
                Cliente = "";
                Avisar(nameof(Cliente));

                await Shell.Current.GoToAsync($"detalle?id={pedido.Pedido.IdPedido}");
            });
        }
    }
}