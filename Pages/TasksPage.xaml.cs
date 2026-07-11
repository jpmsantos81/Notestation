using Notestation.Viewmodels;

namespace Notestation;

public partial class TasksPage : ContentPage
{
    private TasksPageViewModel _viewModel;

    public TasksPage()
    {
        InitializeComponent();
        _viewModel = new TasksPageViewModel();
        BindingContext = _viewModel;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel?.Dispose();
    }

    public async void Voltar(object sender, TappedEventArgs e)
    {
        await _viewModel.VoltarCommand.ExecuteAsync(null);
    }

    public async void AdicionarTarefa(object sender, TappedEventArgs e)
    {
        await _viewModel.AdicionarTarefaCommand.ExecuteAsync(null);
    }

}
