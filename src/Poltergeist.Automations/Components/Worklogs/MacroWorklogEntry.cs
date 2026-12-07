namespace Poltergeist.Automations.Components.Worklogs;

public class MacroWorklogEntry
{
    public DateTime Timestamp { get; init; }

    public string? ProcessorId { get; init; }

    public required MacroWorklogData Data { get; init; }
}
