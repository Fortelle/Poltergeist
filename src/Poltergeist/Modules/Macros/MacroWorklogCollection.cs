using System.Collections;
using System.Text.Json;
using Poltergeist.Automations.Components.Worklogs;

namespace Poltergeist.Modules.Macros;

public class MacroWorklogCollection : IEnumerable<MacroWorklogEntry>
{
    private readonly List<MacroWorklogEntry> Entries = new();

    public void Load(string filepath)
    {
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
            var entry = JsonSerializer.Deserialize<MacroWorklogEntry>(line);
            Entries.Add(entry!);
        }
    }

    public async Task LoadAsync(string filepath)
    {
        if (!File.Exists(filepath))
        {
            return;
        }

        // does not close as expected
        using var fs = File.OpenRead(filepath);
        var array = JsonSerializer.DeserializeAsyncEnumerable<MacroWorklogEntry>(fs, topLevelValues: true);
        if (array is null)
        {
            return;
        }
        await foreach (var entry in array)
        {
            if (entry is null)
            {
                continue;
            }
            Entries.Add(entry);
        }
    }

    public bool HasChanged { get; set; }

    public void Add(MacroWorklogEntry entry)
    {
        Entries.Add(entry);

        HasChanged = true;
    }

    public IEnumerator<MacroWorklogEntry> GetEnumerator() => Entries.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
