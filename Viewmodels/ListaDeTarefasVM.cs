using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notestation.Models;
using Notestation.Services;
using System.Collections.ObjectModel;
using Notestation.Views;
using static Notestation.Views.Core;

namespace Notestation.Viewmodels;

public partial class ListaDeTarefasVM : ObservableObject, IDisposable
{
    private readonly StateService _stateService = App.StateService;
    public ObservableCollection<CardDaTarefa> Cards { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;

    public ListaDeTarefasVM()
    {
        Cards = new ObservableCollection<CardDaTarefa>(_stateService.Cards);
        _stateService.CardFoiSalvo += AdicionarCard;
        _stateService.ListaFoiAtualizada += RecarregarCards;
        _stateService.CardFoiRemovido += RemoverCard;
    }
    [RelayCommand]
    private static async Task AdicionarCardAsync()
    {
        await Shell.Current.GoToAsync("..");
        Popup popup = new CardAddView();

        await MostrarPopupAsync(popup);
        await Shell.Current.GoToAsync(nameof(ListaDeTarefas));
    }
    public void AdicionarCard(CardDaTarefa card)
    {
        if(!Cards.Contains(card))
            Cards.Add(card);
    }
    public void RemoverCard(CardDaTarefa card)
    {
        Cards.Remove(card);
    }

    public void RecarregarCards()
    {
        Cards.Clear();
        foreach (var card in _stateService.Cards)
        {
            Cards.Add(card);
        }
    }

    void IDisposable.Dispose()
    {
        _stateService.CardFoiSalvo -= AdicionarCard;
        _stateService.ListaFoiAtualizada -= RecarregarCards;
        _stateService.CardFoiRemovido -= RemoverCard;

        GC.SuppressFinalize(this);
    }
}