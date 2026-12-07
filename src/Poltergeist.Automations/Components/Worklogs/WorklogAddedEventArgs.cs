namespace Poltergeist.Automations.Components.Worklogs;

public class WorklogAddedEventArgs : EventArgs
{
    public MacroWorklogEntry Entry { get; set; }

    public WorklogAddedEventArgs(MacroWorklogEntry entry)
    {
        Entry = entry;
    }
}
