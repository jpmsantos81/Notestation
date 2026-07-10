namespace Notestation;

using Notestation.Models;
using Notestation.Services;
using Notestation.Viewmodels;

[QueryProperty(nameof(Titulo), "titulo")]
[QueryProperty(nameof(Descricao), "descricao")]
public partial class ListaDeTarefas : ContentPage
{
    private readonly StateService _stateService = App.StateService;
    private readonly ListaDeTarefasVM viewModel;
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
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
        if(Titulo != string.Empty)
            viewModel.Titulo = Titulo;
        if(Descricao != string.Empty)
            viewModel.Descricao = Descricao;

    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ((IDisposable)viewModel).Dispose();
    }

    private async void Voltar(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnCliqueDuplo(object sender, TappedEventArgs e)
    {
        if (e.Parameter is CardDaTarefa card && card.Mutavel)
        {
            var info = new Dictionary<string, object>
            {
                { "cardId", card.Id }
            };
            await Shell.Current.GoToAsync(nameof(TasksPage), info);
        }
    }
}