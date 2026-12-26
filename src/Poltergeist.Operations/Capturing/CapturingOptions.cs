using System.Drawing;

namespace Poltergeist.Operations.Capturing;

public class CapturingOptions
{
    public Bitmap? WorkspaceSnapshot { get; set; }
    public string? SnapshotKey { get; set; }
    public bool? RequiresFullSnapshot { get; set; }
    public bool? IgnoresSnapshot { get; set; }
    public bool? KeepsClientScale { get; set; }
    public Point? Offset { get; set; }
}
