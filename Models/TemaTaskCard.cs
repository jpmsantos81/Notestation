using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Notestation.Models
{
    public partial class TemaTaskCard : ObservableObject
    {
        public string Nome { get; set; } = string.Empty;
        public string FundoDoTitulo { get; set; }
        public string LetraDoTitulo { get; set; }
        public string FundoDaDescricao { get; set; }
        public string LetraDaDescricao { get; set; }
        public bool Mutavel { get; init; }
        public string Id { get; init ; }

        public TemaTaskCard() 
        {
            //var tema = App.StateService.DicionarioTaskCardsTemas.Values.ToArray()[Random.Shared.Next(App.StateService.DicionarioTaskCardsTemas.Count)];
            //Id = tema.Id;
            //Nome = tema.Nome;
            //FundoDoTitulo = tema.FundoDoTitulo;
            //LetraDoTitulo = tema.LetraDoTitulo;
            //FundoDaDescricao = tema.FundoDaDescricao;
            //LetraDaDescricao = tema.LetraDaDescricao;
            //Mutavel = tema.Mutavel;
        }

        [JsonConstructor]
        private TemaTaskCard(string nome, string fundoDoTitulo, string letraDoTitulo, string fundoDaDescricao, string letraDaDescricao, bool mutavel, string id)
        {
            Id = id;
            Nome = nome;
            FundoDoTitulo = fundoDoTitulo;
            LetraDoTitulo = letraDoTitulo;
            FundoDaDescricao = fundoDaDescricao;
            LetraDaDescricao = letraDaDescricao;
            Mutavel = mutavel;
        }
        public static Dictionary<string, TemaTaskCard> TemasPadroes()
        {
            return new Dictionary<string, TemaTaskCard>
            {
                { "PadraoLaranja", new TemaTaskCard {Id = "1", Mutavel = true, Nome = "Padrao Laranja", FundoDoTitulo = "#fffcf3", LetraDoTitulo = "#082319", FundoDaDescricao = "#ff7a28", LetraDaDescricao = "#4c3120" } },
            };
        }
    }
}
