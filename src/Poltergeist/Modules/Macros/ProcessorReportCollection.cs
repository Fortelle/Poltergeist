using System.Collections;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Poltergeist.Automations.Processors;

namespace Poltergeist.Modules.Macros;

public class ProcessorReportCollection : IEnumerable<ProcessorReport>
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        IncludeFields = true,
        Converters =
        {
            new JsonStringEnumConverter(),
        },
    };

    private readonly List<ProcessorReport> Reports = new();

    public string? Filepath { get; set; }

    public void Load(string filepath)
    {
        Filepath = filepath;

        if (!File.Exists(filepath))
        {
            return;
        }

        var lines = File.ReadAllLines(filepath);
        foreach (var line in lines)
        {
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }
            var dict = JsonSerializer.Deserialize<Dictionary<string, JsonNode>>(line);
            if (dict is null)
            {
                continue;
            }
            var report = new ProcessorReport();
            foreach (var (key, jsonNode) in dict)
            {
                if (jsonNode is not null)
                {
                    report.Add(key, jsonNode);
                }
            }
            Reports.Add(report);
        }
    }

    public void Add(ProcessorReport report, bool withSave)
    {
        Reports.Add(report);

        if (withSave)
        {
            if (string.IsNullOrEmpty(Filepath))
            {
                return;
            }

            var text = JsonSerializer.Serialize(report, SerializerOptions);

            var folder = Path.GetDirectoryName(Filepath);
            if (folder is not null && !Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            File.AppendAllLines(Filepath, [text]);
        }
    }

    public IEnumerator<ProcessorReport> GetEnumerator() => Reports.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
