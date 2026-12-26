using System.Drawing;
using Poltergeist.Operations.Inputting;

namespace Poltergeist.Android.HybridEmulators;

public interface IHybridInputService
{
    Point Tap(PositionToken position, HybridInputOptions? options = null);
    Point LongTap(PositionToken position, HybridInputOptions? options = null);
    Point Swipe(PositionToken beginPosition, PositionToken endPosition, HybridInputOptions? options = null);
    Point GetTargetPoint(PositionToken position, HybridInputOptions? options = null);
}
