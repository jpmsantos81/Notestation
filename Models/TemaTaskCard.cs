using CommunityToolkit.Mvvm.ComponentModel;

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
        public string Id { get; init; }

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
            {"0", new("SSJ","#3c2ba7", "#f3ff0c","#ff7a28","#ffffff",false,"0") },
            {"1", new TemaTaskCard(nome:"Padrao Laranja", fundoDoTitulo: "#fffcf3", letraDoTitulo: "#082319", fundoDaDescricao: "#ff7a28", letraDaDescricao: "#4c3120", mutavel: false, id: "1") },
            {"2", new TemaTaskCard(nome:"BR1", fundoDoTitulo: "#f3ff0c", letraDoTitulo: "#02ae32", fundoDaDescricao: "#40319e", letraDaDescricao: "#ffffff", mutavel: false, id: "2") },
            {"3", new TemaTaskCard(nome:"BR2", fundoDoTitulo: "#3c2ba7", letraDoTitulo: "#ffffff", fundoDaDescricao: "#f3ff0c", letraDaDescricao: "#02ae32", mutavel: false, id: "3") },
            {"4", new TemaTaskCard(nome:"BR3", fundoDoTitulo: "#02ae32", letraDoTitulo: "#f3ff0c", fundoDaDescricao: "#3c2ba7", letraDaDescricao: "#ffffff", mutavel: false, id: "4") },
            {"5", new TemaTaskCard(nome:"BR4", fundoDoTitulo: "#3c2ba7", letraDoTitulo: "#f3ff0c", fundoDaDescricao: "#0da03f", letraDaDescricao: "#f3ff0c", mutavel: false, id: "5") },
            {"6", new("Simple Red", "#ff3131", "#ffffff", "#ffffff", "#000000", false, "6")},
            {"7", new("Reverse Red", "#ffffff", "#000000", "#ff3131", "#ffffff", false, "7")},
            {"8", new("Simple Blue", "#3c2ba7", "#ffffff", "#ffffff", "#000000", false, "8")},
            {"9", new("Reverse Blue", "#ffffff", "#000000", "#3c2ba7", "#ffffff", false, "9")},
            {"10", new("Simple Green", "#02ae32", "#ffffff", "#ffffff", "#000000", false, "10")},
            {"11", new("Reverse Green", "#ffffff", "#000000", "#02ae32", "#ffffff", false, "11")},
            {"12", new ("Simple Orange", "#ff7a28", "#ffffff", "#ffffff", "#000000", false, "12")},
            {"13", new("Reverse Orange", "#ffffff", "#000000", "#ff7a28", "#ffffff", false, "13")},
            {"16", new("AllBlack", "#232323", "#a6a6a6", "#3a3a3a", "#a6a6a6", false, "16") },
            {"17", new("Batman", "#232323","#f5df1a","#3a3a3a","#f5df1a",false,"17") },
            {"18", new("AllBlue","#241967","#351bd5","#3668ff","#3c2ba7",false,"18") },
            {"19", new("Charge","#241967", "#f3ff0c","#3c2ba7","#f3ff0c",false, "19") },
        };
    }
}
