using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Notestation.Models
{
    public partial class Tarefa : ObservableObject
    {
        public string Id { get; private set; }
        [ObservableProperty]
        //[field:JsonPropertyName("descricao"), JsonInclude]
        public partial string Descricao { get; set; } = string.Empty;
        [ObservableProperty]
        //[field: JsonPropertyName("concluida"), JsonInclude]
        public partial bool Concluida { get; set; } = false;

        public Tarefa(string descricaoInicial = "Criar uma tarefa")
        {
            Id = Guid.NewGuid().ToString();
            Descricao = descricaoInicial;
        }
        [JsonConstructor]
        private Tarefa(string descricao, bool concluida, string id)
        {
            Id = id;
            Descricao = descricao;
            Concluida = concluida;
        }
    }
}
