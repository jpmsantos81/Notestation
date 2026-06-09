using Notestation.Models;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Notestation.Services;

public class StateService
{
    public ObservableCollection<CardDaTarefa> Cards { get; } = new ObservableCollection<CardDaTarefa>() {  };
    public  Action<CardDaTarefa>? CardFoiSalvo;
    public  Action<CardDaTarefa>? CardFoiRemovido;
    public  Action? ListaFoiAtualizada;
    public  string DataPath { get; } = "teste.json";
    private CardDaTarefa _cardInicio { get; } = new CardDaTarefa("Apresentação do TarefaCard", "Junte suas tarefas\norganize-as em uma lista\ne as conclua")
    {
        Mutavel = false
    };
    public StateService() 
    {
        _cardInicio.Tarefas.Add(new Tarefa("Concluir a tarefa abaixo"));
        _cardInicio.Tarefas.Add(new Tarefa());
        Cards.Add(_cardInicio);
        CarregarEstado();
    }
    private class Dados
    {
        public List<CardDaTarefa> CardsSalvos { get; set; } = new List<CardDaTarefa>();
    }

    private  bool SalvarEstado()
    {
        var dados = new Dados
        {
            CardsSalvos = Cards.Where(c => c.Mutavel).ToList()
        };

        try
        {
            var json = JsonSerializer.Serialize(dados);
            File.WriteAllText(DataPath, json);
        }
        catch
        {
            return false;
        }
        return true;
    }
    private  bool CarregarEstado()
    {

        if (!File.Exists(DataPath))
            return false;
        try
        {
            var json = File.ReadAllText(DataPath);
            var dados = JsonSerializer.Deserialize<Dados>(json);
            if (dados == null)
                return false;
            
            Cards.Clear();
            Cards.Add(_cardInicio);
            foreach (var card in dados.CardsSalvos)
                Cards.Add(card);
            ListaFoiAtualizada?.Invoke();
        }
        catch
        {
            return false;
        }
        return true;
    }
    public  bool AdicionarCard(CardDaTarefa card)
    {
        if (Cards.Any(c => c.Id == card.Id))
            return false;
        Cards.Add(card);
        CardFoiSalvo?.Invoke(card);
        SalvarEstado();
        return true;
    }

    public  bool RemoverCard(CardDaTarefa card)
    {
        bool removido = Cards.Remove(card);
        if (removido)
        {
            CardFoiRemovido?.Invoke(card);
            SalvarEstado();
        }
        return removido;
    }
}