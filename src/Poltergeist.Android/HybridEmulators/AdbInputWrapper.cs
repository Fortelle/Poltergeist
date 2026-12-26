using System.Drawing;
using Poltergeist.Android.Adb;
using Poltergeist.Automations.Processors;
using Poltergeist.Automations.Services;
using Poltergeist.Operations.Inputting;

namespace Poltergeist.Android.HybridEmulators;

public class AdbInputWrapper : MacroService, IHybridInputService
{
    public AdbInputService AdbInputService { get; }

    public AdbInputWrapper(MacroProcessor processor, AdbInputService adbInputService) : base(processor)
    {
        AdbInputService = adbInputService;
    }

    public Point Tap(PositionToken position, HybridInputOptions? options = null)
    {
        return AdbInputService.Tap(position, options: ToAdbInputOptions(options));
    }

    public Point LongTap(PositionToken position, HybridInputOptions? options = null)
    {
        return AdbInputService.LongTap(position, options: ToAdbInputOptions(options));
    }

    public Point Swipe(PositionToken beginPosition, PositionToken endPosition, HybridInputOptions? options = null)
    {
        return AdbInputService.Swipe(beginPosition, endPosition, options: ToAdbInputOptions(options));
    }

    public Point GetTargetPoint(PositionToken position, HybridInputOptions? options = null)
    {
        return AdbInputService.GetTargetPoint(position, options: ToAdbInputOptions(options)).ToWorkspace;
    }

    private static AdbInputOptions? ToAdbInputOptions(HybridInputOptions? options)
    {
        if (options is null)
        {
            return null;
        }

        return new AdbInputOptions()
        {
            Offset = options?.Offset
        };
    }
}
