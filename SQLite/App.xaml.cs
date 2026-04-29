using SQLite.Repositories;

namespace SQLite
{
    public partial class App : Application
    {
        public static ClienteRepository ClienteRepo { get; private set; }
        public App(ClienteRepository repo)
        {
            InitializeComponent();
            ClienteRepo = repo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage());
        }
    }
}