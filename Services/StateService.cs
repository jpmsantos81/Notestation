using CommunityToolkit.Maui.Storage;
using Notestation.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace Notestation.Services;

public partial class StateService
{
    public ObservableCollection<CardDaTarefa> Cards { get; } = [];
    public ObservableCollection<TemaTaskCard> TemasTaskCard { get; } = [];
    public Dictionary<string, TemaTaskCard> DicionarioTemasTaskCard { get; } = [];
    public Dictionary<string, TemaTask> DicionarioTemasTask { get; } = [];
    public Action<CardDaTarefa>? CardFoiSalvo;
    public Action<CardDaTarefa>? CardFoiRemovido;
    public Action? ListaFoiAtualizada;
    public bool _foiCarregado = false;

    private static readonly CardDaTarefa _cardInicio = new CardDaTarefa("Apresentação do TaskCard", "Junte suas tarefas\norganize-as em uma lista e as conclua.\nclique duas vezes para ver suas tarefas.")
    {
        Mutavel = false
    };

    public static string CaminhoDoArquivo()
    {
#if DEBUG
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", "DebugSave.json");
#else
        return Path.Combine(FileSystem.AppDataDirectory, "Saves", "Save.json");
#endif
    }

    private class Dados
    {
        public List<CardDaTarefa> CardsSalvos { get; set; } = new List<CardDaTarefa>();
        public List<TemaTaskCard> TemasCardSalvos { get; set; } = new List<TemaTaskCard>();
        public List<TemaTask> TemasTaskSalvos { get; set; } = new List<TemaTask>();
    }

    public async Task<bool> SalvarEstadoAsync()
    {
        if (!_foiCarregado) return false;

        var dados = new Dados
        {
            CardsSalvos = [.. Cards.Where(c => c.Mutavel)],
            TemasCardSalvos = [.. DicionarioTemasTaskCard.Values.Where(t => t.Mutavel)],
            TemasTaskSalvos = [.. DicionarioTemasTask.Values.Where(t => t.Mutavel)]
        };

        try
        {
            var options = new JsonSerializerOptions
            {
                Converters = { new CardDaTarefaJsonConverter() }
            };
            var json = JsonSerializer.Serialize(dados, options);
            string caminho = await EscreverNoArquivoAsync(json, CaminhoDoArquivo());

            json = await File.ReadAllTextAsync(caminho);
#if DEBUG
            await Shell.Current.DisplayAlertAsync("Dados", json, "OK");
#endif
        }
        catch
#if DEBUG
       (Exception ex)
#endif
        {
#if DEBUG
            await Shell.Current.DisplayAlertAsync("Erro fatal no save", ex.Message, "OK");
#endif
            return false;
        }
        return true;
    }

    public async Task<bool> CarregarEstadoAsync()
    {
        if (_foiCarregado) return true;
        Cards.Add(_cardInicio);
        CardFoiSalvo?.Invoke(_cardInicio);

        foreach (var tema in TemaTaskCard.TemasPadroes())
        {
            DicionarioTemasTaskCard[tema.Value.Id] = tema.Value;
            TemasTaskCard.Add(tema.Value);
        }
        foreach (var tema in TemaTask.TemasPadroes())
        {
            DicionarioTemasTask[tema.Value.Id] = tema.Value;
        }

        string caminho = CaminhoDoArquivo();

        if (!File.Exists(caminho))
        {
#if DEBUG
            await Shell.Current.DisplayAlertAsync("Caminho", "não existe", "OK");
#endif
            _foiCarregado = true;
            return true;
        }
        try
        {
#if DEBUG
            await Shell.Current.DisplayAlertAsync("Caminho", caminho, "OK");
#endif
            var json = await File.ReadAllTextAsync(caminho);
            var options = new JsonSerializerOptions
            {
                Converters = { new CardDaTarefaJsonConverter() }
            };
            var dados = JsonSerializer.Deserialize<Dados>(json, options);
            if (dados == null)
                return false;

            foreach (var card in dados.CardsSalvos)
                Cards.Add(card);
            foreach (var tema in dados.TemasTaskSalvos)
                DicionarioTemasTask[tema.Id] = tema;
            foreach (var tema in dados.TemasCardSalvos)
            {
                TemasTaskCard.Add(tema);
                DicionarioTemasTaskCard[tema.Id] = tema;
            }
            
            ListaFoiAtualizada?.Invoke();
            await SalvarEstadoAsync();
        }
        catch
#if DEBUG
       (Exception ex)
#endif
        {
#if DEBUG
            await Shell.Current.DisplayAlertAsync("Erro ao carregar os dados", ex.Message, "OK");
#endif
            return false;
        }
        _foiCarregado = true;
        return true;
    }

    public async Task LimparDadosLocais()
    {
        if (File.Exists(CaminhoDoArquivo()))
        {
            File.Delete(CaminhoDoArquivo());
            //popup de confirmação
            App.StateService._foiCarregado = false;
            Cards.Clear();
            TemasTaskCard.Clear();
            DicionarioTemasTaskCard.Clear();
            await Shell.Current.DisplayAlertAsync("Dados", "Todos os dados desse dispositivo foram excluídos", "Ok");
        }
        else
        {
            await Shell.Current.DisplayAlertAsync("Dados", "Não há dados salvos para serem excluídos", "Ok");
        }
    }

    public async Task<bool> AdicionarCardAsync(CardDaTarefa card)
    {
        if (Cards.Any(c => c.Id == card.Id) || (!card.Mutavel && Cards.Any(c => !c.Mutavel)))
            return false;
        Cards.Add(card);
        CardFoiSalvo?.Invoke(card);
        return await SalvarEstadoAsync();
    }

    public async Task<bool> AdicionarTaskAsync(CardDaTarefa card, Tarefa task)
    {
        if(!Cards.Any(c => c.Id != task.Id)) return false;
        card.Tarefas.Add(task);
        return await SalvarEstadoAsync();
    }
    public async Task<bool> AdicionarTaskAsync(string cardId, Tarefa task)
    {
        var card = Cards.FirstOrDefault(c => c.Id == cardId);
        if (card == null) return false;
        return await AdicionarTaskAsync(card, task);
    }
    public async Task<bool> RemoverCardAsync(CardDaTarefa card)
    {
        bool removido = Cards.Remove(card);
        if (removido)
        {
            CardFoiRemovido?.Invoke(card);
            return await SalvarEstadoAsync();
        }
        return removido;
    }

    public static async Task<string> EscreverNoArquivoAsync(string json, params string[] local)
    {
        string caminhoDoArquivo = Path.Combine(local);

        string? caminhoDasPastas = Path.GetDirectoryName(caminhoDoArquivo);

        if (!string.IsNullOrEmpty(caminhoDasPastas))
        {
            Directory.CreateDirectory(caminhoDasPastas);
        }

        await File.WriteAllTextAsync(caminhoDoArquivo, json);
        return caminhoDoArquivo;
    }

    public static async Task<string> EscreverNoArquivoAsync(object obj, params string[] local)
    {
        try
        {
            string json = JsonSerializer.Serialize(obj);
            return await EscreverNoArquivoAsync(json, local);
        }
        catch
        {
            return "";
        }
    }
    public async Task EscolherArquivoParaCarregar()
    {
        var tiposDeArquivoCustomizados = new FilePickerFileType
        (
            new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                // No Android, usamos Mime Types
                { DevicePlatform.Android, new[] { "application/json", "text/plain" } },
                
                // No iOS/macOS, usamos identificadores UTType
                { DevicePlatform.iOS, new[] { "public.json", "public.plain-text" } },
                { DevicePlatform.MacCatalyst, new[] { "public.json", "public.plain-text" } },
                
                // No Windows, usamos as extensões diretamente
                { DevicePlatform.WinUI, new[] { ".json", ".txt" } }
            }
        );
        var opcoes = new PickOptions
        {
            PickerTitle = "Selecione o arquivo Notestation com os dados salvos (.json, .txt)",
            FileTypes = tiposDeArquivoCustomizados
        };
        try
        {
            FileResult? resultado = await FilePicker.Default.PickAsync(opcoes);

            if (resultado != null)
            {
                string nomeArquivo = resultado.FileName;

                using Stream fluxoDados = await resultado.OpenReadAsync();
                var data = await JsonSerializer.DeserializeAsync<Dados>(fluxoDados);

                if (data != null)
                {
                    await EscreverNoArquivoAsync(data, CaminhoDoArquivo());
                    _foiCarregado = false;

                    await Shell.Current.DisplayAlertAsync($"Sucesso em Carregar {nomeArquivo}", JsonSerializer.Serialize(data), "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Erro", $"Falha ao abrir arquivo:\n{ex.Message}", "OK");
        }
    }

    public static async Task ExportarDadosAsync()
    {
        try
        {
            using var streamOrigem = File.OpenRead(CaminhoDoArquivo());
            var resultado = await FileSaver.Default.SaveAsync("dados_notestation.json", streamOrigem, CancellationToken.None);

            if (resultado.IsSuccessful)
                await Shell.Current.DisplayAlertAsync("Dados", $"Seus dados foram salvos com sucesso em {resultado.FilePath}.", "OK");
            else await Shell.Current.DisplayAlertAsync("Dados", "Seus dados não foram exportados.", "OK");
        }
        catch (Exception ex)
        {
            if (ex.Message == $"Could not find file '{CaminhoDoArquivo()}'.")
                await Shell.Current.DisplayAlertAsync("Dados", "Não há dados salvos para serem exportados.", "OK");
            else await Shell.Current.DisplayAlertAsync("Erro ao exportar os dados salvos", ex.Message, "OK");
        }
    }
}
