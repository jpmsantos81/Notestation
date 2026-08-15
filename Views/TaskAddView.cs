using CommunityToolkit.Maui.Views;
using Notestation.Models;
using static Notestation.Views.Core;

namespace Notestation.Views
{
    public partial class TaskAddView : Popup
    {
        public TaskAddView(CardDaTarefa card)
        {
            ValorObservado<TemaTask> temaAtual = new();
            ValorObservado<TemaTask> temaCompleto = new(TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)]);
            ValorObservado<TemaTask> temaIncompleto = new(TemaTask.TemasPadroes().Values.ToArray()[Random.Shared.Next(0, TemaTask.TemasPadroes().Count)]);
            ValorObservado<bool> concluido = new(true);

            Border borderPopup = BorderPadrao();
            VerticalStackLayout vsl = new() {Spacing = 10};
            ScrollView scroll = new()
            {
                Content = vsl,
                HorizontalOptions = LayoutOptions.Center,
                MaximumWidthRequest = 600
            };
            Border input = InputPadrao(out Editor editor, new(10, 5), "Nova Tarefa");
            Border task = CoreTask(out var label, out var borda, out var check, out var edicao, () => concluido.Valor = !concluido.Valor);
            Border btnAvancado = BotaoPadrao("Configurações Avançadas", (a, b) => { }); //configuração avançada
            Border btnConfirmar = BotaoPadrao("Confirmar", async (s,a) => await addTAsk());

            borderPopup.Content = scroll;
            editor.MaxLength = 500;
            vsl.Add(input);
            vsl.Add(task);
            vsl.Add(btnAvancado);
            vsl.Add(btnConfirmar);

            void alterarTema() 
            {
                if (concluido.Valor) temaAtual = temaCompleto;
                else temaAtual = temaIncompleto;

                label.TextColor = Color.Parse(temaAtual.Valor.CorDaLetra);
                borda.Color = Color.Parse(temaAtual.Valor.CorDaBorda);
                edicao.Color = Color.Parse(temaAtual.Valor.CorDaEdicao);
                task.BackgroundColor = Color.Parse(temaAtual.Valor.CorDoFundo);
                if (concluido.Valor) check.Color = Color.Parse(temaAtual.Valor.CorDoCheck);
                else check.Color = Colors.Transparent;
            }
            async Task addTAsk()
            {
                var tarefa = new Tarefa(label.Text,temaIncompleto.Valor,temaCompleto.Valor, concluido.Valor);
                await App.StateService.AdicionarTaskAsync(card, tarefa);
                await CloseAsync();
            }

            concluido.Changed += (c) => 
            {
                alterarTema();
            };
            editor.TextChanged += (s, a) =>
            { 
                if (s is Editor edit)
                {
                    if(!string.IsNullOrEmpty(edit.Text))
                        label.Text = edit.Text;
                    else label.Text = "Nova Tarefa";
                }
            };

            Background = Colors.Transparent;
            Content = borderPopup;
        }
    }
}
