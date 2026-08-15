using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls.Shapes;
using Notestation.Models;
using static Notestation.Views.Core;

namespace Notestation.Views
{
    public partial class CardAddView : Popup
    {
        public CardAddView(string titulo = "", string descricao = "", TemaTaskCard? tema = null)
        {
            Picker picker = new();
            Border fundoDescricao = CoreTaskCard(out var borderTitulo, out var lblTitulo, out var lblDescricao);

            if (!string.IsNullOrWhiteSpace(titulo))
                lblTitulo.Text = titulo;
            if (!string.IsNullOrWhiteSpace(descricao))
                lblDescricao.Text = descricao;
       
            Border btn = BotaoPadrao("Escolher tema", async (s, a) =>
            {
                await CloseAsync();
            });

            fundoDescricao.VerticalOptions = LayoutOptions.Center;

            var vsl = new VerticalStackLayout
            {
                Spacing = 10
            };

            var scroll = new ScrollView
            {
                Content = vsl,
                HorizontalOptions = LayoutOptions.Center,
                MaximumWidthRequest = 580
            };
            BackgroundColor = Colors.Transparent;
            Content = new Border
            {
                Margin = 0,
                Padding = 20,
                StrokeThickness = 0,
                BackgroundColor = Color.FromRgba("#13513a"),
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(25)
                },
                Content = scroll
            };

            var views = new List<View>
            {
                TituloLabel("ADICIONAR TASKCARD"),
                InputPadrao(out var inputTitulo, new Thickness(10, 5), "Titulo do card"),
                InputPadrao(out var inputDescricao, new Thickness(10, 5), "Descrição do card"),
                fundoDescricao,
                picker
            };
            foreach (View v in views)
                vsl.Add(v);
            TemaTaskCard? temaTaskCard = null;

            inputTitulo.MaxLength = 28;
            inputDescricao.MaxLength = 55;
            inputTitulo.TextChanged += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(inputTitulo.Text))
                    lblTitulo.Text = "Digite o Titulo do card";
                else
                    lblTitulo.Text = inputTitulo.Text;
            };
            inputDescricao.TextChanged += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(inputDescricao.Text))
                    lblDescricao.Text = "...";
                else
                    lblDescricao.Text = inputDescricao.Text;
            };
            picker.SelectedIndexChanged += (s, e) =>
            {
                if (s is Picker p)
                {
                    if (p.SelectedItem is string temaSelecionado && App.StateService.TemasTaskCard.FirstOrDefault(t=>t.Nome == temaSelecionado) is TemaTaskCard tema )
                    {
                        fundoDescricao.BackgroundColor = Color.Parse(tema.FundoDaDescricao);
                        borderTitulo.BackgroundColor = Color.Parse(tema.FundoDoTitulo);
                        lblTitulo.TextColor = Color.Parse(tema.LetraDoTitulo);
                        lblDescricao.TextColor = Color.Parse(tema.LetraDaDescricao);
                        temaTaskCard = tema;

                        p.TextColor = Color.Parse(tema.LetraDoTitulo);
                        p.BackgroundColor = Color.Parse(tema.FundoDoTitulo);
                    }
                }
            };
            picker.ItemsSource = App.StateService.TemasTaskCard.Select(t => t.Nome).ToList();
            if (tema != null)
                picker.SelectedItem = tema.Nome;
            else
                picker.SelectedIndex = new Random().Next(0, App.StateService.TemasTaskCard.Count);

            vsl.Add(BotaoPadrao("CONFIRMAR", async (s, a) =>
            {
                if (string.IsNullOrWhiteSpace(inputTitulo.Text))
                {
                    await Shell.Current.DisplayAlertAsync("Erro", "O título do card não pode estar vazio.", "OK");
                    return;
                }
                if (string.IsNullOrWhiteSpace(inputDescricao.Text))
                {
                    bool criarMesmoAssim = await Shell.Current.DisplayAlertAsync("TaskCard", "A descrição do TaskCard está vazia.", "Criar mesmo assim", "Cancelar");
                    if (!criarMesmoAssim)
                        return;
                }

                if (string.IsNullOrWhiteSpace(inputDescricao.Text)) await App.StateService.AdicionarCardAsync(new CardDaTarefa(inputTitulo.Text, "...", temaTaskCard));
                else await App.StateService.AdicionarCardAsync(new CardDaTarefa(inputTitulo.Text, inputDescricao.Text, temaTaskCard));

                await CloseAsync();
            }));
        }
    }
}
