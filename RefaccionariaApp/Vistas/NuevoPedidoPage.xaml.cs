namespace RefaccionariaApp.Vistas;

public partial class NuevoPedidoPage : ContentPage
{
    private readonly NuevoPedidoVM vm;

    public NuevoPedidoPage(NuevoPedidoVM vm)
    {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        vm.Cargar.Execute(null);
    }
}