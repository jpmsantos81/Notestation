using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls.Shapes;
using Notestation.Models;
using static Notestation.Views.Core;

namespace Notestation.Views;

public partial class ConfiguracoesPopup : Popup
{
    public ConfiguracoesPopup()
    {
        double t = 60;
        BackgroundColor = Colors.Transparent;
        var popupteste = PopupPadrao(vsl: out _, 10, TituloLabel(out var titulo, "Testes Maui"), InputPadrao(out var editor, new(10, 5)));
        editor.TextChanged += (s, e) =>
        {
            editor.Text = $"Largura: {popupteste.Width}, Altura: {editor.Height}";
        };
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
                Spacing = 10,
                Children =
                {
                    //itens da pagina
                    TituloLabel("CONFIGURAÇÕES"),
                    TituloLabel("DADOS SALVOS"),
                    GridAutomatico
                    (
                        new Grid
                        {
                            Margin= 10,
                            ColumnSpacing = 10,
                            ColumnDefinitions =
                            [
                                new ColumnDefinition{Width = GridLength.Star},
                                new ColumnDefinition{Width = GridLength.Star},
                                new ColumnDefinition{Width = GridLength.Star},
                                new ColumnDefinition{Width = GridLength.Star}
                            ]
                        },
                        [
                            ImagemBotao("import_icon.png", async (s, a) => await App.StateService.EscolherArquivoParaCarregar(), t, t),
                            ImagemBotao("export_icon.png", async (s,a) => await Services.StateService.ExportarDadosAsync(), t,t),
                            ImagemBotao("nuvem_icon.png",  async (s,a) =>
                            {
                                await CloseAsync();
                                //if(!App.StateService._foiCarregado)
                                //{
                                //    await Shell.Current.GoToAsync(nameof(ListaDeTarefas));
                                //    await Task.Delay(1000);
                                //    await Shell.Current.GoToAsync("..");
                                //    await Task.Delay(200);
                                //}
                                //await Shell.Current.GoToAsync(nameof(TemasSelectPage));
                                await MostrarPopupAsync(PopupPadrao(vsl: out _, 15,
                                    InputPadrao(out _, new(10,5)),
                                    CoreTask(out _, out _, out _)
                                    ));
                            },
                            t,t),
                            ImagemBotao("delete_icon.png", async (s,a) => await App.StateService.LimparDadosLocais(), t,t)
                        ]
                    )
                }
            }
        };
    }
}