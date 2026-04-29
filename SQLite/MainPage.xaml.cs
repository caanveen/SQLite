using Bogus;
using System.Collections.ObjectModel;
using SQLite.Repositories;
using SQLite.Clases;

namespace SQLite
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Cliente> Clientes { get; set; }
        public Cliente Cliente { get; set; }
        //public ICommand InsertarOrActualizarCommand { get; set; }

        public MainPage()
        {
            InitializeComponent();
            RefreshCollectionView();
            GenerarNuevoCliente();

        }

        private void GenerarNuevoCliente()
        {
            Cliente = new Faker<Cliente>()
                .RuleFor(x => x.Nombres, f => f.Name.FirstName())
                .RuleFor(x => x.Apellidos, f => f.Name.LastName())
                .RuleFor(x => x.Direccion, f => f.Address.FullAddress())
                .RuleFor(x => x.Telefono, f => f.Phone.PhoneNumber())
                .RuleFor(x => x.Email, f => f.Internet.Email())
                .RuleFor(x => x.Edad, f => f.Random.Int(18, 80))
                .Generate();

            LlenarEntrysPage(Cliente);
        }

        private void RefreshCollectionView()
        {
            var clientesObtenidos = App.ClienteRepo.ObtenerTodos();
            Console.WriteLine($"🔍 Clientes obtenidos de BD: {clientesObtenidos?.Count}");

            //Clientes.Clear();
            // Limpiar y agregar para que ObservableCollection notifique los cambios
            if (clientesObtenidos != null)
            {
                Clientes = new ObservableCollection<Cliente>(clientesObtenidos);
            }
            Console.WriteLine($"📊 Clientes en ObservableCollection: {Clientes.Count}");

            ClientesCollection.ItemsSource = new ObservableCollection<Cliente>(Clientes);

        }

        private void LlenarEntrysPage(Cliente cliente)
        {
            Id.Text = cliente.Id != 0 ? cliente.Id.ToString() : "0";
            Nombres.Text = cliente.Nombres;
            Apellidos.Text = cliente.Apellidos;
            Email.Text = cliente.Email;
            Direccion.Text = cliente.Direccion;
            Telefono.Text = cliente.Telefono;
            Edad.Text = cliente.Edad.ToString();
        }

        private void LimpiarEntryPage()
        {
            Id.Text = "";
            Nombres.Text = "";
            Apellidos.Text = "";
            Email.Text = "";
            Direccion.Text = "";
            Telefono.Text = "";
            Edad.Text = "";
        }

        private void Enviar_Clicked(object sender, EventArgs e)
        {
            var cliente = new Cliente();
            cliente.Id = Id.Text != "" ? Convert.ToInt32(Id.Text) : 0;
            cliente.Nombres = Nombres.Text;
            cliente.Apellidos = Apellidos.Text;
            cliente.Email = Email.Text;
            cliente.Direccion = Direccion.Text;
            cliente.Telefono = Telefono.Text;
            cliente.Edad = Convert.ToInt32(Edad.Text);
            try
            {
                App.ClienteRepo.InsertarOrActualizar(cliente);
                DisplayAlert("Mensaje", $"{App.ClienteRepo.StatusMessage}", "OK");
                RefreshCollectionView();
                GenerarNuevoCliente();
            }
            catch (Exception ex)
            {
                DisplayAlert("Mensaje", $"{App.ClienteRepo.StatusMessage}", "OK");
            }
        }

        private void OnSelectedClient(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
            {
                DisplayAlert("Mensaje", "No hay elementos seleccionados", "OK");
            }

            // Obtenemos el cliente seleccionado
            var clienteSeleccionado = e.CurrentSelection.FirstOrDefault() as Cliente;
            if (clienteSeleccionado != null)
            {
                // Aquí ya tienes el objeto seleccionado
                Id.Text = clienteSeleccionado.Id.ToString();
                Nombres.Text = clienteSeleccionado.Nombres;
                Apellidos.Text = clienteSeleccionado.Apellidos;
                Direccion.Text = clienteSeleccionado.Direccion;
                Telefono.Text = clienteSeleccionado.Telefono;
                Email.Text = clienteSeleccionado.Email;
                Edad.Text = clienteSeleccionado.Edad.ToString();
            }

            // Si quieres limpiar la selección después de usarla
            //((CollectionView)sender).SelectedItem = null;
        }

        private async void SwipeItem_EliminarCliente(object sender, EventArgs e)
        {
            var swipeItem = sender as SwipeItem;

            if (swipeItem.BindingContext is Cliente cliente)
            {
                bool answer = await DisplayAlert("Confirmar",
                    $"¿Eliminar a {cliente.Nombres} {cliente.Apellidos}?",
                    "Sí",
                    "No"
                );

                if (answer)
                {
                    try
                    {
                        // Eliminar de la colección
                        App.ClienteRepo.Eliminar(cliente.Id);
                        // Opcional: Mostrar mensaje de confirmación
                        DisplayAlert("Éxito", "Registro eliminado", "OK");
                        RefreshCollectionView();
                        LimpiarEntryPage();
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", ex.Message, "OK");
                        return;
                    }

                }
            }
        }

        private void Enviar_DB_Clicked(object sender, EventArgs e)
        {
            ShareDatabaseFile();
        }

        public async Task ShareDatabaseFile()
        {
            string sourcePath = Path.Combine(FileSystem.AppDataDirectory, "DemoDatabase.db3");

            if (!File.Exists(sourcePath))
            {
                await Shell.Current.DisplayAlert("Error", "No se encontró la base de datos", "OK");
                return;
            }

            try
            {
                // Copiar a cache para compartir
                string tempPath = Path.Combine(FileSystem.CacheDirectory, "SqliteDemo_Database.db3");
                File.Copy(sourcePath, tempPath, true);

                await Share.Default.RequestAsync(new ShareFileRequest
                {
                    Title = "Exportar Base de Datos SqliteDemo",
                    File = new ShareFile(tempPath)
                });
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"No se pudo compartir archivo: {ex.Message}", "OK");
            }
        }
    }

}

