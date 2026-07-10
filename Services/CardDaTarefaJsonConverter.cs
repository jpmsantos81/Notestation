using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Notestation.Models;

namespace Notestation.Services;

public class CardDaTarefaJsonConverter : JsonConverter<CardDaTarefa>
{
    public override CardDaTarefa Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
        {
            var root = doc.RootElement;

            var titulo = root.GetProperty("Titulo").GetString() ?? string.Empty;
            var descricao = root.GetProperty("Descricao").GetString() ?? string.Empty;
            var id = root.GetProperty("Id").GetString() ?? string.Empty;
            var temaId = root.GetProperty("Tema").GetString() ?? string.Empty;
            var mutavel = root.TryGetProperty("Mutavel", out var mutavelProp) 
                ? mutavelProp.GetBoolean() 
                : true;

            // Chamar o construtor privado via reflection
            var constructor = typeof(CardDaTarefa).GetConstructor(
                BindingFlags.NonPublic | BindingFlags.Instance,
                null,
                [typeof(string), typeof(string), typeof(string), typeof(string)],
                null
            );

            if (constructor == null)
                throw new JsonException("Construtor privado de CardDaTarefa não encontrado");

            var card = (CardDaTarefa)constructor.Invoke([titulo, descricao, id, temaId])!;
            card.Mutavel = mutavel;

            // Desserializar as tarefas
            if (root.TryGetProperty("Tarefas", out var tarefasElement))
            {
                var tarefas = JsonSerializer.Deserialize<List<Tarefa>>(tarefasElement.GetRawText(), options) ?? [];
                foreach (var tarefa in tarefas)
                {
                    card.Tarefas.Add(tarefa);
                }
            }

            return card;
        }
    }

    public override void Write(Utf8JsonWriter writer, CardDaTarefa value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        writer.WritePropertyName("Tarefas");
        JsonSerializer.Serialize(writer, value.Tarefas, options);

        writer.WriteString("Titulo", value.Titulo);
        writer.WriteString("Descricao", value.Descricao);
        writer.WriteString("Tema", value.TemaId);
        writer.WriteString("Id", value.Id);
        writer.WriteBoolean("Mutavel", value.Mutavel);

        writer.WriteEndObject();
    }
}