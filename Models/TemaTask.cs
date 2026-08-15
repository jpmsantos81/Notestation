using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Notestation.Models
{
    public partial class TemaTask : ObservableObject
    {
        public string Nome { get; set; }
        public string CorDoFundo { get; set; }
        public string CorDaLetra { get; set; }

        [ObservableProperty]
        public partial string CorDaBorda { get; set; }
        [ObservableProperty]
        public partial string CorDoCheck { get; set; }
        [ObservableProperty]
        public partial string CorDaEdicao { get; set; }
        public bool Mutavel { get; init; }
        public string Id { get; init; }

        public TemaTask(string nome, string corDoFundo, string corDaLetra, string corDaBorda, string corDoCheck, string corDaEdicao, bool mutavel = true, string id = null!)
        {
            Nome = nome;
            CorDoFundo = corDoFundo;
            CorDaLetra = corDaLetra;
            CorDaBorda = corDaBorda;
            CorDoCheck = corDoCheck;
            CorDaEdicao = corDaEdicao;
            Mutavel = mutavel;
            Id = id ?? Guid.NewGuid().ToString();
        }

        public static Dictionary<string, TemaTask> TemasPadroes() => new()
        {
            {"0", new("Capuccino", corDoFundo:"#fff8e6",corDaLetra:"#4c3120",corDaBorda:"#4c3120",corDoCheck:"#4c3120", corDaEdicao: "#4c3120",false, "0") },
            {"1", new("Café", corDoFundo: "#4c3120", corDaLetra: "#ffffff", corDaBorda: "#fff8e6", corDoCheck: "#fff8e6", corDaEdicao: "#ffffff ",false, "1") },
            //{"2", new("Café", corDoFundo: "#4c3120", corDaLetra: "#ffffff", corDaBorda: "#fff8e6", corDoCheck: "#fff8e6", false, "0") }
        };
    }
}
