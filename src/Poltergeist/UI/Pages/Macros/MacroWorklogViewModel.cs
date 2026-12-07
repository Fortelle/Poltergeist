using Poltergeist.Automations.Components.Worklogs;
using Poltergeist.Automations.Structures;

namespace Poltergeist.UI.Pages.Macros;

public class MacroWorklogViewModel
{
    public DateTime Timestamp { get; set; }

    public string? Description { get; set; }

    public string? Comment { get; set; }

    public IconInfo? Icon { get; set; }

    public MacroWorklogViewModel(MacroWorklogEntry entry)
    {
        Timestamp = entry.Timestamp;
        Description = entry.Data.Description;
        Comment = entry.Data.Comment;

        if (entry.Data.Icon is not null)
        {
            Icon = IconInfo.FromString(entry.Data.Icon);
        }
    }
}
