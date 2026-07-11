using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.Design;
using System.Text.Json.Serialization;

namespace Notestation.Models
{
    public partial class Tarefa : ObservableObject
    {
        public string Id { get; init; }
        [ObservableProperty]
        public partial string Descricao { get; set; } = string.Empty;
        [ObservableProperty]
        public partial bool Concluida { get; set; } = false;

        [JsonIgnore]
        public TemaTask Tema { get; set; }
        public string TemaId { get; set; } = string.Empty;

        public Tarefa(string descricaoInicial = "Criar uma tarefa", TemaTask? tema = null)
        {
            Id = Guid.NewGuid().ToString();
            Descricao = descricaoInicial;
            if (tema != null) Tema = tema;
            else Tema = TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)];
            TemaId = Tema.Id;
        }
        [JsonConstructor]
        private Tarefa(string descricao, bool concluida, string id, string temaId)
        {
            Id = id;
            Descricao = descricao;
            Concluida = concluida;

            var temaEncontrado = App.StateService.DicionarioTemasTask.Values.FirstOrDefault(t => t.Id == temaId);
            if (temaEncontrado != null)
            {
                Tema = temaEncontrado;
            }
            else
            {
                Tema = TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)];
            }
        }
    }
}
