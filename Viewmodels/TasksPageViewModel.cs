using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notestation.Models;
using Notestation.Services;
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

    public TasksPageViewModel()
    {
    }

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
    public void OnCheckChanged(Tarefa tarefa)
    {
        if (tarefa != null)
        {
            if(tarefa.Concluida)
            {
                
            }
            else
            {
                // A tarefa foi desmarcada como concluída
                // Aqui você pode adicionar a lógica para lidar com a tarefa não concluída
                // Por exemplo, você pode atualizar o estado da tarefa no banco de dados ou em uma lista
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
        Card.Tarefas.Add(new Tarefa("Nova Tarefa"));
        //var popup = PopupPadrao(scroll: out _, out var vsl, 580,
        //    [
        //    TituloLabel("ADICIONAR TASK"),

        //    ]);
    }

    public void Dispose()
    {
    }
}
