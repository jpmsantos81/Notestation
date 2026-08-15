using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notestation.Models;
using Notestation.Services;
using Notestation.Views;
using System.ComponentModel;
using static Notestation.Views.Core;

namespace Notestation.Viewmodels;

[QueryProperty(nameof(CardId), "cardId")]
public partial class TasksPageViewModel : ObservableObject
{
    private readonly StateService _stateService = App.StateService;

    [ObservableProperty]
    public partial string CardId { get; set; } = string.Empty;
    [ObservableProperty]
    public partial CardDaTarefa Card { get; set; } = new("Nova Lista");

    partial void OnCardIdChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            var cardEncontrado = _stateService.Cards.FirstOrDefault(c => c.Id == value);
            if (cardEncontrado != null)
            {
                Card = cardEncontrado;
            }
        }
    }
    [RelayCommand]
    public static async Task Check(Tarefa tarefa)
    {
        tarefa?.Concluida = !tarefa.Concluida;
        await App.StateService.SalvarEstadoAsync();
    }

    [RelayCommand]
    public async Task Voltar()
    {
        await Shell.Current.GoToAsync("//"+nameof(MainPage)+"//"+nameof(ListaDeTarefas));
    }

    [RelayCommand]
    public async Task AdicionarTarefa()
    {
        var info = new Dictionary<string, object>
        {
            { "cardId", Card.Id }
        };
        await Shell.Current.GoToAsync("//" + nameof(MainPage));
        await MostrarPopupAsync(new TaskAddView(Card));
        await Shell.Current.GoToAsync("//" + nameof(MainPage) + "//" + nameof(ListaDeTarefas)+"//"+nameof(TasksPage),info);
    }
    public void Dispose()
    {
    }
}
