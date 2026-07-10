using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notestation.Models;
using Notestation.Services;

namespace Notestation.Viewmodels;

[QueryProperty(nameof(CardId), "cardId")]
public partial class TasksPageViewModel : ObservableObject
{
    private readonly StateService _stateService = App.StateService;

    [ObservableProperty]
    public partial string CardId { get; set; } = string.Empty;
    [ObservableProperty]
    public partial CardDaTarefa Card { get; set; } = new("Nova Lista");

    public TasksPageViewModel()
    {
    }

    partial void OnCardIdChanged(string value)
    {
        // Buscar o card na coleção do StateService usando o ID
        if (!string.IsNullOrEmpty(value))
        {
            var foundCard = _stateService.Cards.FirstOrDefault(c => c.Id == value);
            if (foundCard != null)
            {
                Card = foundCard;
            }
        }
    }

    [RelayCommand]
    public async Task Voltar()
    {
        await Shell.Current.GoToAsync("//"+nameof(MainPage)+"//"+nameof(ListaDeTarefas));
    }

    [RelayCommand]
    public async Task AdicionarTarefa()
    {
        var novaTarefa = new Tarefa();
        Card.Tarefas.Add(novaTarefa);
    }

    public void Dispose()
    {
    }
}
