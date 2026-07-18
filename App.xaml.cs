using Notestation.Services;

namespace Notestation
{
    public partial class App : Application
    {
        public static StateService StateService { get; private set; } = new StateService();
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}