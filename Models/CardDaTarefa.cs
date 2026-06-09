using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace Notestation.Models
{
    public partial class CardDaTarefa : ObservableObject
    {
        public ObservableCollection<Tarefa> Tarefas { get; set; } = new ObservableCollection<Tarefa>();

        [ObservableProperty]
        private string titulo;
        [ObservableProperty]
        private string descricao;
        public string Id { get; } = Guid.NewGuid().ToString();
        public bool Mutavel { get; set; } = true;
        public CardDaTarefa(string titulo, string descricao = "...")
        {
            Titulo = titulo;
            Descricao = descricao;
        }
    }
}
