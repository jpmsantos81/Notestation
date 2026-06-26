using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls.Shapes;

namespace Notestation.Views
{
    public static class Core
    {
        public static async Task<CommunityToolkit.Maui.Core.IPopupResult> MostrarPopupAsync(Popup popup)
        {
            return await Shell.Current.ShowPopupAsync(popup, new PopupOptions
            {
                Shape = null
            });
        }
        public static Popup PopupPadrao(double spacing = 10, params View[] views)
        {
            var p = new Popup
            {
                BackgroundColor = Colors.Transparent,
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
                    Content = new VerticalStackLayout
                    {
                        Spacing = spacing
                    }
                }
            };

            if (p.Content is Border border && border.Content is VerticalStackLayout vsl)
                foreach (var view in views)
                    vsl.Add(view);

            return p;
        }
        public static Border EntryPadrao(out Editor entry, Thickness padding)
        {
            entry = new Editor
            {
                Opacity = 100,
                TextColor = Color.FromRgba("#4c3120"),
                FontAttributes = FontAttributes.Bold,
                FontSize = 26,
                IsTextPredictionEnabled = true,
                HorizontalTextAlignment = TextAlignment.Start,
                VerticalTextAlignment = TextAlignment.Center,
                FontFamily = "CyGroteskWideBold",
                Margin = 0,
                CharacterSpacing = 0,
                AutoSize = EditorAutoSizeOption.TextChanges

            };
            var label = new Label
            {
                Text = "Testettete",
                //TextColor = Color.FromRgba("#4c3120"),
                TextColor = Colors.Transparent,
                FontFamily = "CyGroteskWideBold",
                FontAttributes = FontAttributes.Bold,
                FontSize = 26,
                Margin = new Thickness(5,0),
                HorizontalTextAlignment = TextAlignment.Start,
                VerticalTextAlignment = TextAlignment.Center
            };
            entry.TextChanged += (sender, e) =>
            {
                if (sender is Editor entry1)
                {
                    label.Text = entry1.Text;
                }
            };
                var border = new Border
            {
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(17)
                },
                Padding = padding,
                BackgroundColor = Color.FromRgba("#fffcf3"),
                Stroke = Color.FromRgba("#082319"),
                StrokeThickness = 6,
                Content = new Grid
                {
                    label,
                    entry
                }
            };
            return border;
        }

        public static Border TituloLabel(string texto, int tamanho = 26, string corFundo = "#082319", string corLetra = "#fffbf0")
        {
            return new Border
            {
                Padding = 16,
                StrokeThickness = 0,
                BackgroundColor = Color.Parse(corFundo),
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(23)
                },
                Content = new Label
                {
                    Text = texto,
                    TextColor = Color.Parse(corLetra),
                    FontFamily = "CyGroteskWideBold",
                    VerticalTextAlignment = TextAlignment.Center,
                    HorizontalTextAlignment = TextAlignment.Center,
                    FontAttributes = FontAttributes.Bold,
                    FontSize = tamanho
                }
            };
        }
        public static Border ImagemBotao(string imagem, Action<object?, TappedEventArgs> action, double largura = 20, double altura = 20, string fundo = "#082319")
        {
            var evento = new TapGestureRecognizer();
            evento.Tapped += (s, a) => action?.Invoke(s, a);

            return new Border
            {
                Padding = 13,
                StrokeThickness = 0,
                VerticalOptions = LayoutOptions.Center,
                GestureRecognizers = { evento },
                BackgroundColor = Color.Parse(fundo),
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(23)
                },
                Content = new Image
                {
                    HeightRequest = altura,
                    WidthRequest = largura,
                    Source = imagem,
                    Aspect = Aspect.AspectFit
                }
            };
        }

        public static Grid GridAutomatico(Grid g, params View[] view)
        {
            g.Clear();
            int linhas = g.RowDefinitions.Count;
            int colunas = g.ColumnDefinitions.Count;
            if (linhas == 0) linhas = 1;
            if (colunas == 0) colunas = 1;
            int iL = 0;
            int iC = 0;
            foreach (View v in view)
            {
                g.Add(v);
                g.SetColumn(v, iC);
                g.SetRow(v, iL);
                iC++;

                if (iC >= colunas)
                {
                    iC = 0;
                    iL++;
                }
                if (iL >= linhas)
                    break;
            }
            return g;
        }
    }
}
