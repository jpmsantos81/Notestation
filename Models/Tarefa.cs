using CommunityToolkit.Mvvm.ComponentModel;

namespace Notestation.Models
{
    public partial class Tarefa : ObservableObject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        [ObservableProperty]
        private string descricao;
        [ObservableProperty]
        private bool concluida = false;
        public Tarefa(string descricao = "Criar uma tarefa")
        {
            Descricao = descricao;
        }
    }
}
