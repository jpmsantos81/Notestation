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
        public static Popup PopupPadrao(out VerticalStackLayout vsl, double spacing = 16, params View[] views)
        {
            vsl = new VerticalStackLayout
            {
                Spacing = spacing
            };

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
                    Content = vsl
                }
            };

            foreach (var view in views)
                vsl.Add(view);

            return p;
        }
        public static Popup PopupPadrao(out ScrollView scroll, out VerticalStackLayout vsl, double largura = 600, params View[] views)
        {
            vsl = new VerticalStackLayout
            {
                Spacing = 10
            };

            scroll = new ScrollView
            {
                Content = vsl,
                HorizontalOptions = LayoutOptions.Center,
                MaximumWidthRequest = largura
            };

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
                    Content = scroll
                }
            };

            foreach (var view in views)
                vsl.Add(view);

            return p;
        }
        public static Popup PopupPadrao(out HorizontalStackLayout hsl, double spacing = 10, params View[] views)
        {
            hsl = new HorizontalStackLayout
            {
                Spacing = spacing
            };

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
                    Content = hsl
                }
            };

            foreach (var view in views)
                hsl.Add(view);

            return p;
        }

        public static Border BorderPadrao()
        {
            return new Border
            {
                Margin = 0,
                Padding = 20,
                StrokeThickness = 0,
                BackgroundColor = Color.FromRgba("#13513a"),
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(25)
                }
            };
        }

        /// <param name="padding">Espaçamento da borda até o conteúdo. Padrão: new(10,5)</param>
        public static Border InputPadrao(out Editor editor, Thickness padding, string placeholder = "", int largura = 20)
        {
            editor = new Editor
            {
                Opacity = 100,
                TextColor = Color.FromRgba("#13513a"),
                FontAttributes = FontAttributes.Bold,
                FontSize = 26,
                HorizontalTextAlignment = TextAlignment.Start,
                VerticalTextAlignment = TextAlignment.Center,
                FontFamily = "CyGroteskWideBold",
                Margin = 0,
                CharacterSpacing = 0,
                PlaceholderColor = Color.FromRgba("#a6a6a6"),
                Placeholder = placeholder,
                AutoSize = EditorAutoSizeOption.TextChanges

            };
            var label = new Label
            {
                Text = string.Empty,
                TextColor = Colors.Transparent,
                FontFamily = "CyGroteskWideBold",
                FontAttributes = FontAttributes.Bold,
                FontSize = 26,
                Margin = new Thickness(5, 0),
                HorizontalTextAlignment = TextAlignment.Start,
                VerticalTextAlignment = TextAlignment.Center
            };
            for (int i = 0; i < largura; i++)
                label.Text += "w";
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
                    editor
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
        public static Border TituloLabel(out Label label, string texto, int tamanho = 26, string corFundo = "#082319", string corLetra = "#fffbf0")
        {
            var border = TituloLabel(texto, tamanho, corFundo, corLetra);
            if (border.Content is Label l) label = l;
            else label = new Label();
            return border;
        }
        public static Border BotaoPadrao(string texto, Action<object?, TappedEventArgs> acao)
        {
            var evento = new TapGestureRecognizer();
            evento.Tapped += (s, a) => acao?.Invoke(s, a);

            return new Border
            {
                Padding = 2,
                StrokeThickness = 6,
                Stroke = Color.FromRgba("#07b574"),
                BackgroundColor = Color.FromRgba("#082319"),
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(22)
                },
                Content = new Button
                {
                    BackgroundColor = Colors.Transparent,
                    Text = texto,
                    TextColor = Color.FromRgba("#07b574"),
                    FontFamily = "CyGroteskWideBold",
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 25,
                    GestureRecognizers = { evento }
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

        public static Border CoreTaskCard(out Border borderTitulo, out Label lblTitulo, out Label lblDescricao)
        {
            lblTitulo = new Label
            {
                FontSize = 32,
                FontFamily = "CyGroteskWideBold",
                FontAttributes = FontAttributes.Bold,
                Text = "Titulo do card",
                LineBreakMode = LineBreakMode.TailTruncation,
                MaxLines = 1
            };

            lblDescricao = new Label
            {
                FontSize = 16,
                FontFamily = "OpenSansRegular",
                Text = "Descrição do card",
                Margin = new Thickness(10, 5),
                LineBreakMode = LineBreakMode.WordWrap,
                VerticalOptions = LayoutOptions.Start,
                MaxLines = 3
            };

            borderTitulo = new Border
            {
                StrokeThickness = 0,
                Padding = 10,
                Content = lblTitulo,
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(23)
                },
            };

            var borderPrincipal = new Border
            {
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = new CornerRadius(26)
                },
                Content = new VerticalStackLayout
                {
                    Children =
                    {
                        borderTitulo,
                        lblDescricao
                    }
                }
            };

            return borderPrincipal;
        }

        public static Border CoreTask(out Label descricao, out FontImageSource borda, out FontImageSource check, out FontImageSource edicao, Action? acao)
        {
            TapGestureRecognizer tapGestureRecognizer = new();
            tapGestureRecognizer.Tapped += (s, a) => acao?.Invoke();

            descricao = new Label
            {
                Text ="Nova Tarefa",
                FontSize = 16,
                FontFamily = "LeagueSpartan",
                TextColor = Colors.White,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Fill,
                HorizontalTextAlignment = TextAlignment.Start,
                LineBreakMode = LineBreakMode.WordWrap
            };

            borda = new FontImageSource
            {
                FontFamily = "MaterialIconsNew",
                Glyph = "\uE835",
                Size = 256,
                Color = Colors.White
            };
            check = new FontImageSource
            {
                FontFamily = "MaterialIconsNew",
                Glyph = "\uE876",
                Size = 256,
                Color = Colors.Red
            };
            edicao = new FontImageSource
            {
                FontFamily = "MaterialIconsNew",
                Glyph = "\uE8B8",
                Size = 256,
                Color = Colors.White
            };
            var bordaImg = new Image
            {
                Aspect = Aspect.AspectFit,
                WidthRequest = 40,
                HeightRequest = 40,
                Source = borda
            };

            var checkImg = new Image
            {
                Aspect = Aspect.AspectFit,
                WidthRequest = 35,
                Opacity = 1,
                Source = check,
                GestureRecognizers = {}
            };

            var edicaoImg = new Image
            {
                Aspect = Aspect.AspectFit,
                WidthRequest = 24,
                HeightRequest = 24,
                VerticalOptions = LayoutOptions.Start,
                Source = edicao
            };
            var gridCheck = new Grid
            {
                Margin = new Thickness(3, 0, 20, 0),
                Children =
                {
                    bordaImg,
                    checkImg
                },
                GestureRecognizers = { tapGestureRecognizer }
            };

            Grid layout = GridAutomatico(new Grid
            {
                ColumnDefinitions =
                [
                    new ColumnDefinition{Width = GridLength.Auto},
                    new ColumnDefinition{Width = GridLength.Star},
                    new ColumnDefinition{Width = GridLength.Auto}
                ]
            },
            gridCheck,
            descricao,
            edicaoImg
            );
            return new Border
            {
                BackgroundColor = Colors.Black,
                StrokeThickness = 0,
                Padding = 10,
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = 10
                },
                Content = layout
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
