using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using RefaccionariaApp.Simulacion;

namespace RefaccionariaApp.ViewModels
{
    public sealed class DetallePedidoVM : ViewModelBase
    {
        private readonly ISimulador sim;

        public SesionPedido? Sesion { get; private set; }
        public ObservableCollection<Linea> Lineas { get; } = [];
        public decimal Total { get; private set; }
        public string TextoDomicilio { get; set; } = "";
        public ObservableCollection<Destino> Destinos { get; } = [];
        public Destino? Elegido { get; set; }

        public ICommand Actualizar { get; }
        public ICommand Continuar { get; }
        public ICommand Cancelar { get; }
        public ICommand Sucursal { get; }
        public ICommand Buscar { get; }
        public ICommand Enviar { get; }
        public ICommand Mapa { get; }
        public ICommand Creditos { get; }

        public DetallePedidoVM(TiendaApi api, ISimulador sim)
        {
            this.sim = sim;

            Actualizar = Orden(async () =>
            {
                if (Sesion is not { } sesion) return;
                long marca = SesionPedido.Marca();
                var detalle = await api.Detalle(sesion.Id);

                if (sesion != Sesion) return;

                sesion.DesdeLectura(detalle.Pedido, marca);
                Llenar(Lineas, detalle.Detalles);
                Total = detalle.Total;
                Avisar(nameof(Total));
            });

            Continuar = Orden(() => sim.Ejecutar(Id, AccionPedido.Continuar), false);
            Sucursal = Orden(() => sim.Ejecutar(Id, AccionPedido.Sucursal), false);
            Cancelar = Orden(() => sim.Cancelar(Id), false);

            Buscar = Orden(async () =>
            {
                Elegido = null;
                Avisar(nameof(Elegido));
                Destinos.Clear();

                if (string.IsNullOrWhiteSpace(TextoDomicilio))
                    throw new ArgumentException("Escribe la direccion para iniciar.");

                Llenar(Destinos, await api.BuscarDestino(TextoDomicilio));
            });

            Enviar = Orden(() => sim.Ejecutar(Id, AccionPedido.Domicilio,
                Elegido ?? throw new ArgumentException("Selecciona un domicilio.")), false);

            Mapa = Orden(async () =>
            {
                var d = Elegido ?? throw new ArgumentException("Selecciona un domicilio.");
                var url = string.Create(CultureInfo.InvariantCulture,
                    $"https://www.openstreetmap.org/?mlat={d.Latitud}&mlon={d.Longitud}#map=17/{d.Latitud}/{d.Longitud}");
                await Launcher.Default.OpenAsync(new Uri(url));
            });

            Creditos = Orden(async () =>
            {
                await Launcher.Default.OpenAsync(new Uri("https://www.geoapify.com/"));
            });
        }

        private int Id => Sesion?.Id
            ?? throw new InvalidOperationException("Falta el numero de pedido.");

        public void Usar(int id)
        {
            Sesion = sim.Sesion(id);
            Avisar(nameof(Sesion));
        }
    }
}