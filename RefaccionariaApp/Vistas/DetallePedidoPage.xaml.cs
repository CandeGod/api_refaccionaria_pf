namespace RefaccionariaApp.Vistas;

public partial class DetallePedidoPage : ContentPage, IQueryAttributable
{
    private readonly DetallePedidoVM vm;
    private bool visible;

    public DetallePedidoPage(DetallePedidoVM vm)
    {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var valor) &&
            int.TryParse(valor.ToString(), out var id) && id > 0)
        {
            vm.Usar(id);
            if (visible) vm.Actualizar.Execute(null);
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        visible = true;
        if (vm.Sesion is not null) vm.Actualizar.Execute(null);
    }

    protected override void OnDisappearing()
    {
        visible = false;
        base.OnDisappearing();
    }
}