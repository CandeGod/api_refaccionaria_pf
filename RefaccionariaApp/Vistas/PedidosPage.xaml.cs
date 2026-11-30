namespace RefaccionariaApp.Vistas;

public partial class PedidosPage : ContentPage
{
    private readonly PedidosVM vm;

    public PedidosPage(PedidosVM vm)
    {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        vm.Actualizar.Execute(null);
    }
}