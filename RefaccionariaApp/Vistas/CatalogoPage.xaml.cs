namespace RefaccionariaApp.Vistas;

public partial class CatalogoPage : ContentPage
{
    private readonly CatalogoVM vm;

    public CatalogoPage(CatalogoVM vm)
    {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        vm.Buscar.Execute(null);
    }
}