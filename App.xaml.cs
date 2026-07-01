using CommunityToolkit.Maui.Views;
using Notestation.Services;
using static Notestation.Views.Core;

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