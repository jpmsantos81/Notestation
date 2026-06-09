using CommunityToolkit.Mvvm.ComponentModel;
using Notestation.Services;
using Notestation.Models;
using System.Collections.ObjectModel;

namespace Notestation.Viewmodels;

public partial class ListaDeTarefasVM : ObservableObject, IDisposable
{
    private readonly StateService _stateService = App.StateService;
    [ObservableProperty]
    private ObservableCollection<CardDaTarefa> cards;

    public ListaDeTarefasVM()
    {
        Cards = new ObservableCollection<CardDaTarefa>(_stateService.Cards);
        _stateService.CardFoiSalvo += AdicionarCard;
        _stateService.ListaFoiAtualizada += RecarregarCards;
        _stateService.CardFoiRemovido += RemoverCard;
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
        Cards = _stateService.Cards;
    }

    void IDisposable.Dispose()
    {
        _stateService.CardFoiSalvo -= AdicionarCard;
        _stateService.ListaFoiAtualizada -= RecarregarCards;
        _stateService.CardFoiRemovido -= RemoverCard;
    }
}
