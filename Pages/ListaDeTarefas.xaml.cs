namespace Notestation;

using Notestation.Models;
using Notestation.Services;
using Notestation.Viewmodels;

public partial class ListaDeTarefas : ContentPage
{
    private readonly StateService stateService = App.StateService;
    ListaDeTarefasVM viewModel;
    public ListaDeTarefas()
	{
        InitializeComponent();
        viewModel = new ListaDeTarefasVM();
        BindingContext = viewModel;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ((IDisposable)viewModel).Dispose();
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
    }

    private async void AdicionarCard(object sender, TappedEventArgs e)
    {
        App.StateService.AdicionarCard(new CardDaTarefa("teste"));
        // StateService.AdicionarCard(new Models.CardDaTarefa("Tarefaa", "Id do negócio"));
        //await Shell.Current.CurrentPage.ShowPopupAsync(new NovaTarefaPopup());
    }

    private async void Voltar(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}