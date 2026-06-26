using Notestation.Services;
using Notestation.Views;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui;

namespace Notestation
{
    public partial class MainPage : ContentPage
    {
        private StateService _stateService = App.StateService;
        
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
            Shell.Current.Window.SizeChanged += (x, y) => Tamanho.Text = $"x:{(int)Shell.Current.Window.Width} y:{(int)Shell.Current.Window.Height}";
        }

        private async void IrParaListas(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ListaDeTarefas));
        }
        private async void IrParaTrabalhos(object sender, TappedEventArgs e)
        {
            await DisplayAlertAsync("Navegação", "Indo para a página de Trabalhos!", "OK");
        }

        private async void Configuracoes(object sender, TappedEventArgs e)
        {
            _ = Shell.Current.ShowPopupAsync(new ConfiguracoesPopup(), new PopupOptions
            {
                Shape = null
            });
        }
    }
}
