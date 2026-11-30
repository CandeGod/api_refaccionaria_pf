
namespace RefaccionariaApp.ViewModels
{
    public abstract class Observable : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Avisar([CallerMemberName] string? nombre = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));

        protected void Todo() => Avisar(null);
    }

    public abstract class ViewModelBase : Observable
    {
        private bool ocupada;
        private string mensaje = "";

        public string Mensaje
        {
            get => mensaje;
            protected set { mensaje = value; Avisar(); }
        }

        protected ICommand Orden(Func<Task> tarea, bool exclusiva = true)
        {
            bool ejecutando = false;

            return new Command(async () =>
            {
                if (ejecutando || (exclusiva && ocupada)) return;

                ejecutando = true;
                if (exclusiva) ocupada = true;

                try
                {
                    Mensaje = "";
                    await tarea();
                }
                catch (HttpRequestException)
                {
                    Mensaje = "error la conexion con la api";
                }
                catch (OperationCanceledException)
                {
                    Mensaje = "no se pudo cumplir, intenta nuevamente";
                }
                catch (Exception e)
                {
                    Mensaje = e.Message;
                }
                finally
                {
                    ejecutando = false;
                    if (exclusiva) ocupada = false;
                }
            });
        }

        protected static void Llenar<T>(ObservableCollection<T> lista, IEnumerable<T> elementos)
        {
            lista.Clear();
            foreach (var elemento in elementos) lista.Add(elemento);
        }
    }
}