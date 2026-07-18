using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace Notestation.Models
{
    public partial class CardDaTarefa : ObservableObject
    {
        public ObservableCollection<Tarefa> Tarefas { get; set; } = [];

        [ObservableProperty]
        public partial string Titulo { get; set; }
        [ObservableProperty]
        public partial string Descricao { get; set; }
        [JsonIgnore]
        public TemaTaskCard Tema { get; set; }
        [JsonPropertyName("Tema")]
        public string TemaId { get; set; } = string.Empty;
        public string Id { get; init; }
        public bool Mutavel { get; set; } = true;
        public CardDaTarefa(string titulo, string descricao = "...", TemaTaskCard?  tema = null)
        {
            Titulo = titulo;
            Descricao = descricao;
            Id = Guid.NewGuid().ToString();
            if(tema != null) Tema = tema;
            else Tema = TemaTaskCard.TemasPadroes().Values.ToArray()[Random.Shared.Next(0,TemaTaskCard.TemasPadroes().Count)];
            TemaId = Tema.Id;
        }
        [JsonConstructor]
        private CardDaTarefa(string titulo, string descricao, string id, string tema)
        {
            Id = id;
            Titulo = titulo;
            Descricao = descricao;
            TemaId = tema;

            // Buscar o tema pelo ID no dicionário de temas
            var temaEncontrado = App.StateService.DicionarioTemasTaskCard.TryGetValue(tema, out var temaTaskCard) ? temaTaskCard : null;
            if (temaEncontrado != null)
            {
                Tema = temaEncontrado;
            }
            else
            {
                // Se não encontrar, usar um tema padrão
                Tema = TemaTaskCard.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTaskCard.TemasPadroes().Count)];
            }
            TemaId = Tema.Id;
        }
    }
}
