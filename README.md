# api_refaccionaria_pf
Api y app del proyecto final de topicos de programacion

API en Java SpringBoot

////////////PUNTOS A EVALUAR///////////////////////////

1.Clases abstractas y encampsulamiento
son las clases de EtapaSimulacion dentro de la app en simulacion/etapa.cs y viewModelBase en ViewModels/ViewModelBase.cs. 
En ViewModels/NuevoPedidoVM.cs LineaCarrito.Cantidad valida las unidades antes de que se guarden en el campo privado de cantidad.

2.Herencia
en simulacion/etapas.cs, recoleccion, verificacion, empaquetado y envio heredan de EtapaSimulacion y cada uno define su propia duracion.

3.Interfaces
en Servicios/recursoApi.cs, RecursoApi<T> implementa a IRecursoApi<T> 
y tambien en Simulacion/Simulador.cs implementa a ISimulador.DetallePedidoVM

4.Polimorfismo
en simulacion/simulador.cs el foreach de Procesar recorre una List<EtapaSimulacion>
en simulacion/etapas.cs ejecutar llama a Duracion(pedido)

5.Genericos
en servicios/RecursoApi.cs la clase de RecursoApi<T> tiene la restriccion de where T:class
en servicios/TiendaApi.cs se ven dos usos del mismo metodo generico Enviar<R>

6.Interfaz MAUI y MVVM
Las pantallas de vistas se enlazan con sus clases en los ViewModels

7.Navegacion y listas
en App.Shell..xaml.cs se registra la ruta de detalle. en viewmodels/pedidosVM.cs abrir envia el id con GoToAsync.
vistas/detallepedidoPage.xaml.cs lo recibe en ApplyQueryAttributes.
en vistas/pedidoPage.xaml, CollectionView y DataTemplate dibujan cada fila

8.Operacion asyncrona
en simulacion.simulador.cs animar usa Task,Run.
en simulacion/etapas.cs ejecutar espera cada segundo con await Task.Delay(1000, token)

9.progreso y cancelacion
en simulacion/etapas.cs ejecutar recibe IProgress<Avance> y un CancellationToken. 
Vistas/DetallePedidoPage.xaml enlaza la progressbar con sesion.fraccion.
en simulacion/simulador.cs cancelar llama a s.fuente?.cancel(), espera la tarea y confirma la cancelacion a la api.

10.sincronizacion de hilos
en simulacion/simulador.cs Sesion usa lock al buscar o agregar un pedido al diccionario compartido.
animar utiliza la pantalla con mainThread.InvokeOnMainThreadAsync

11.SQL Server y relaciones
en el archivo .sql hay 4 tablas
las llaves foraneas enlazan refaccion con categoria, y detallePedido con pedido y refaccion.

12.CRUD y dos consultas JOIN
crud de refacciones en viewmodels/CatalogoVM.cs, esta buscar, guardar y eliminar
en java controllers.CatalogoController.java tiene listar, crear, editar y eliminar.
primer join en repositories/refaccionRepository.java
segundo join en repositories/detallePedidorepository.java
