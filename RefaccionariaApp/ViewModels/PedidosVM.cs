using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RefaccionariaApp.Simulacion;

namespace RefaccionariaApp.ViewModels
{
    public sealed class PedidosVM : ViewModelBase
    {
        public ObservableCollection<SesionPedido> Lista { get; } = [];
        public SesionPedido? Elegido { get; set; }
        public ICommand Actualizar { get; }
        public ICommand Abrir { get; }

        public PedidosVM(TiendaApi api, ISimulador sim)
        {
            Actualizar = Orden(async () =>
            {
                long marca = SesionPedido.Marca();
                var pedidos = await api.Pedidos();

                Llenar(Lista, pedidos.Select(p =>
                {
                    var sesion = sim.Sesion(p.IdPedido);
                    sesion.DesdeLectura(p, marca);
                    return sesion;
                }));
            });

            Abrir = Orden(() => Elegido is null
                ? throw new ArgumentException("Selecciona un pedido.")
                : Shell.Current.GoToAsync($"detalle?id={Elegido.Id}"));
        }
    }
}