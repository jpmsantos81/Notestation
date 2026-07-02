using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Notestation.Models
{
    public partial class TemaTaskCard : ObservableObject
    {
        public string Nome { get; set; } = string.Empty;
        public string FundoDoTitulo { get; set; } = string.Empty;
        public string LetraDoTitulo { get; set; } = string.Empty;
        public string FundoDaDescricao { get; set; } = string.Empty;
        public string LetraDaDescricao { get; set; } = string.Empty;
        public bool Mutavel { get; init; }
        public string Id { get; init ; }

        public TemaTaskCard(string nome, string fundoDoTitulo, string letraDoTitulo, string fundoDaDescricao, string letraDaDescricao, bool mutavel = true, string id = null!)
        {
            Nome = nome;
            FundoDoTitulo = fundoDoTitulo;
            LetraDoTitulo = letraDoTitulo;
            FundoDaDescricao = fundoDaDescricao;
            LetraDaDescricao = letraDaDescricao;
            Mutavel = mutavel;
            Id = id ?? Guid.NewGuid().ToString();
        }

        public static Dictionary<string, TemaTaskCard> TemasPadroes() => new()
        {
            { "Padrao Laranja", new TemaTaskCard(nome:"Padrao Laranja", fundoDoTitulo: "#fffcf3", letraDoTitulo: "#082319", fundoDaDescricao: "#ff7a28", letraDaDescricao: "#4c3120", mutavel: false, id: "1") },
            { "Brasil-1", new TemaTaskCard(nome:"Brasil-1", fundoDoTitulo: "#f3ff0c", letraDoTitulo: "#02ae32", fundoDaDescricao: "#40319e", letraDaDescricao: "#ffffff", mutavel: false, id: "2") },
            { "Brasil-2", new TemaTaskCard(nome:"Brasil-2", fundoDoTitulo: "#3c2ba7", letraDoTitulo: "#ffffff", fundoDaDescricao: "#f3ff0c", letraDaDescricao: "#02ae32", mutavel: false, id: "3") },
            { "Brasil-3", new TemaTaskCard(nome:"Brasil-3", fundoDoTitulo: "#02ae32", letraDoTitulo: "#f3ff0c", fundoDaDescricao: "#3c2ba7", letraDaDescricao: "#ffffff", mutavel: false, id: "4") },
            { "Brasil-4", new TemaTaskCard(nome:"Brasil-4", fundoDoTitulo: "#3c2ba7", letraDoTitulo: "#f3ff0c", fundoDaDescricao: "#0da03f", letraDaDescricao: "#f3ff0c", mutavel: false, id: "5") }
        };
    }
}
