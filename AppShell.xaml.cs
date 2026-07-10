using Notestation;

namespace Notestation
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(ListaDeTarefas), typeof(ListaDeTarefas));
            Routing.RegisterRoute(nameof(TasksPage), typeof(TasksPage));
            Routing.RegisterRoute(nameof(TemasSelectPage), typeof(TemasSelectPage));
        }
    }
}
