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
        [ObservableProperty]
        public partial TemaTaskCard Tema { get; set; }
        public string Id { get; init; }
        public bool Mutavel { get; set; } = true;
        public CardDaTarefa(string titulo, string descricao = "...")
        {
            Titulo = titulo;
            Descricao = descricao;
            Id = Guid.NewGuid().ToString();
            Tema = TemaTaskCard.TemasPadroes().Values.ToArray()[Random.Shared.Next(0,TemaTaskCard.TemasPadroes().Count)];
        }
        [JsonConstructor]
        private CardDaTarefa(string titulo, string descricao, string id, TemaTaskCard tema)
        {
            Id = id;
            Titulo = titulo;
            Descricao = descricao;
            Tema = tema;
        }
    }
}
