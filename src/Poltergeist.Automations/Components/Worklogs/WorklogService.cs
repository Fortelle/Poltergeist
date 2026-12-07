using System.Diagnostics.CodeAnalysis;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Poltergeist.Automations.Processors;
using Poltergeist.Automations.Services;

namespace Poltergeist.Automations.Components.Worklogs;

public class WorklogService : MacroService
{
    public const string WorklogFilename = "worklog.jsonl";

    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
    };

    private StreamWriter? FileWriter;

    public WorklogService(MacroProcessor processor) : base(processor)
    {
    }

    public void Add(MacroWorklogData data)
    {
        var entry = new MacroWorklogEntry()
        {
            Timestamp = DateTime.Now,
            ProcessorId = Processor.ProcessorId,
            Data = data,
        };
        var args = new WorklogAddedEventArgs(entry);
        Processor.RaiseEvent(ProcessorEvent.WorklogAdded, args);

        if (OpenStream())
        {
            var json = JsonSerializer.Serialize(entry, SerializerOptions);
            FileWriter.WriteLine(json);
        }
    }

    public void Add(string description)
    {
        Add(new MacroWorklogData()
        {
            Description = description,
        });
    }

    public IEnumerable<MacroWorklogEntry> ReadHistory()
    {
        if (Processor.IsIncognitoMode())
        {
            yield break;
        }

        var filepath = GetFilepath();

        if (string.IsNullOrEmpty(filepath))
        {
            yield break;
        }

        if (!File.Exists(filepath))
        {
            yield break;
        }

        CloseStream();

        using var sr = new StreamReader(filepath);
        while (sr.Peek() >= 0)
        {
            var line = sr.ReadLine();

            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            var entry = JsonSerializer.Deserialize<MacroWorklogEntry>(line);
            yield return entry!;
        }
    }

    private string? GetFilepath()
    {
        if (!Processor.Environments.TryGetValue<string>("private_folder", out var privateFolder))
        {
            return null;
        }

        return Path.Combine(privateFolder, WorklogFilename);
    }

    [MemberNotNullWhen(true, nameof(FileWriter))]
    private bool OpenStream()
    {
        if (FileWriter is not null)
        {
            return true;
        }

        if (Processor.IsIncognitoMode())
        {
            return false;
        }

        var filepath = GetFilepath();

        if (string.IsNullOrEmpty(filepath))
        {
            return false;
        }

        var folder = Path.GetDirectoryName(filepath);
        if (folder is not null)
        {
            Directory.CreateDirectory(folder);
        }

        FileWriter = new StreamWriter(filepath, append: true);

        return true;
    }

    private void CloseStream()
    {
        FileWriter?.Dispose();
        FileWriter = null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CloseStream();
        }

        base.Dispose(disposing);
    }
}
