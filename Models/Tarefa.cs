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
        public double OpacidadeDoCheck => Concluida ? 1 : 0;
        [JsonIgnore]
        public TemaTask Tema => Concluida ? TemaCheck : TemaPrincipal;
        [JsonIgnore]
        public TemaTask TemaPrincipal { get; set; } = null!;
        public string TemaPrincipalId { get; set; } = string.Empty;
        [JsonIgnore]
        public TemaTask TemaCheck { get; set; }
        public string TemaCheckId { get; set; } = string.Empty;

        public Tarefa(string descricaoInicial = "Criar uma tarefa", TemaTask? temaPrincipal = null, TemaTask? temaCheck = null, bool concluida = false)
        {
            Id = Guid.NewGuid().ToString();
            Descricao = descricaoInicial;
            Concluida = concluida;
            if (temaPrincipal != null) TemaPrincipal = temaPrincipal;
            else TemaPrincipal = TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)];
            TemaPrincipalId = TemaPrincipal.Id;

            if (temaCheck != null) TemaCheck = temaCheck;
            else TemaCheck = TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)];
            TemaCheckId = TemaCheck.Id;
        }
        [JsonConstructor]
        private Tarefa(string descricao, bool concluida, string id, string temaPrincipalId, string temaCheckId)
        {
            Id = id;
            Descricao = descricao;

            var temaEncontrado = App.StateService.DicionarioTemasTask.TryGetValue(temaPrincipalId, out var tema) ? tema : null;
            if (temaEncontrado != null) TemaPrincipal = temaEncontrado;
            else TemaPrincipal = TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)];

            var temaCheckEncontrado = App.StateService.DicionarioTemasTask.TryGetValue(temaCheckId, out var temaCheck) ? temaCheck : null;
            if (temaCheckEncontrado != null) TemaCheck = temaCheckEncontrado;
            else TemaCheck = TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)];

            TemaPrincipalId = TemaPrincipal.Id;
            TemaCheckId = TemaCheck.Id;
            Concluida = concluida;
        }

        partial void OnConcluidaChanged(bool value)
        {
            OnPropertyChanged(nameof(OpacidadeDoCheck));
            OnPropertyChanged(nameof(Tema));
        }
    }
}
