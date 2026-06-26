namespace Notestation;

using Notestation.Models;
using Notestation.Services;
using Notestation.Viewmodels;

public partial class ListaDeTarefas : ContentPage
{
    private readonly StateService _stateService = App.StateService;
    private ListaDeTarefasVM viewModel;
    public ListaDeTarefas()
	{
        InitializeComponent();
        viewModel = new ListaDeTarefasVM();
        BindingContext = viewModel;
    }
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await MainThread.InvokeOnMainThreadAsync(async () => {
            if (!_stateService._foiCarregado)
            { 
                Carregador.IsRunning = true;
                Carregador.IsVisible = true;
                await Task.Delay(1000);
                bool carregou = await _stateService.CarregarEstadoAsync();
                Carregador.IsRunning = false;
                Carregador.IsVisible = false;
            }
        });
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ((IDisposable)viewModel).Dispose();
    }

    private async void AdicionarCard(object sender, TappedEventArgs e)
    {
        await App.StateService.AdicionarCardAsync(new CardDaTarefa("teste") { Tarefas={new Tarefa() } });
        // StateService.AdicionarCard(new Models.CardDaTarefa("Tarefaa", "Id do negócio"));
        // await Shell.Current.CurrentPage.ShowPopupAsync(new NovaTarefaPopup());
    }

    private async void Voltar(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}