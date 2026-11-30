namespace RefaccionariaApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("detalle", typeof(RefaccionariaApp.Vistas.DetallePedidoPage));
	}
}
