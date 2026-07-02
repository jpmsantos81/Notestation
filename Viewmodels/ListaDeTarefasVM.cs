using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notestation.Models;
using Notestation.Services;
using System.Collections.ObjectModel;
using static Notestation.Views.Core;

namespace Notestation.Viewmodels;

public partial class ListaDeTarefasVM : ObservableObject, IDisposable
{
    private readonly StateService _stateService = App.StateService;
    [ObservableProperty]
    public partial ObservableCollection<CardDaTarefa> Cards { get; set; }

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
        Picker picker = new();

        var fundoDescricao = CoreTaskCard(out var borderTitulo, out var lblTitulo, out var lblDescricao);
        fundoDescricao.VerticalOptions = LayoutOptions.Center;

        Popup popup = PopupPadrao(vsl: out var vsl, 10,
            TituloLabel("ADICIONAR TASKCARD"),
            InputPadrao(out var inputTitulo, new Thickness(10, 5), "Titulo do card"),
            InputPadrao(out var inputDescricao, new Thickness(10, 5), "Descrição do card"),
            fundoDescricao,
            picker
        );

        inputTitulo.MaxLength = 15;
        inputDescricao.MaxLength = 55;
        
        picker.SelectedIndexChanged += (s, e) =>
        {
            if(s is Picker p)
            {
                if(p.SelectedItem is string temaSelecionado && App.StateService.DicionarioTemasTaskCard.TryGetValue(temaSelecionado, out var tema))
                {
                    fundoDescricao.BackgroundColor = Color.Parse(tema.FundoDaDescricao);
                    borderTitulo.BackgroundColor = Color.Parse(tema.FundoDoTitulo);
                    lblTitulo.TextColor = Color.Parse(tema.LetraDoTitulo);
                    lblDescricao.TextColor = Color.Parse(tema.LetraDaDescricao);
                }
            }
        };
        picker.ItemsSource = App.StateService.DicionarioTemasTaskCard.Keys.ToList();
        picker.SelectedIndex = 0;

        vsl.Add(BotaoPadrao("CONFIRMAR", async (s, a) =>
        {
            if (string.IsNullOrWhiteSpace(inputTitulo.Text))
            {
                await Shell.Current.DisplayAlertAsync("Erro", "O título do card não pode estar vazio.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(inputDescricao.Text))
            {
                bool criarMesmoAssim = await Shell.Current.DisplayAlertAsync("TaskCard", "A descrição do TaskCard está vazia.", "Criar mesmo assim", "Cancelar");
                if (!criarMesmoAssim)
                    return;
            }

            if (string.IsNullOrWhiteSpace(inputDescricao.Text)) await App.StateService.AdicionarCardAsync(new CardDaTarefa(inputTitulo.Text, "..."));
            else await App.StateService.AdicionarCardAsync(new CardDaTarefa(inputTitulo.Text, inputDescricao.Text));

            await popup.CloseAsync();
        }));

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
        // Em vez de trocar a instância, atualizar o conteúdo mantendo a mesma ObservableCollection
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