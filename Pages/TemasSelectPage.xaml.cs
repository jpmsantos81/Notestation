using Notestation.Models;
using Notestation.Services;
using System.Collections.ObjectModel;

namespace Notestation;

[QueryProperty(nameof(Titulo), "titulo")]
[QueryProperty(nameof(Descricao), "descricao")]
public partial class TemasSelectPage : ContentPage
{
    public ObservableCollection<TemaTaskCard> Temas { get; set; } = new();
    public string Titulo { get; set; } = "";
    public string Descricao { get; set; } = "";
    public TemasSelectPage()
	{
		InitializeComponent();
        BindingContext = this;
    }
    protected async override void OnAppearing()
    {
        base.OnAppearing();

        foreach (var tema in App.StateService.TemasTaskCard)
        {
            Temas.Add(tema);
        }
    }

    public async void Voltar(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
    public async void OnCliqueDuplo(object sender, TappedEventArgs e)
    {
        if (e.Parameter is TemaTaskCard tema)
        {
            var info = new Dictionary<string, object>
            {
                { "tema", tema },
                { "titulo", Titulo },
                { "descricao", Descricao }
            };
            await Shell.Current.GoToAsync(nameof(ListaDeTarefas),info);
        }
    }
}