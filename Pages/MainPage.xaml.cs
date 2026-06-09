using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls.Shapes;

namespace Notestation
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        public async void IrParaListas(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ListaDeTarefas));
        }
        public async void IrParaTrabalhos(object sender, TappedEventArgs e)
        {
            await DisplayAlertAsync("Navegação", "Indo para a página de Trabalhos!", "OK");
        }
    }
}
