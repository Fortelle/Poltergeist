using System.Drawing;
using Microsoft.Extensions.Options;
using Poltergeist.Android.Adb;
using Poltergeist.Automations.Processors;
using Poltergeist.Automations.Services;
using Poltergeist.Automations.Utilities.Windows;
using Poltergeist.Operations.Inputting;
using Poltergeist.Operations.Timers;

namespace Poltergeist.Android.HybridEmulators;

public class ScreenInputWrapper : MacroService, IHybridInputService
{
    public MouseSendInputService MouseSendInputService { get; }
    private readonly AdbInputOptions AdbDefaultOptions;
    private readonly TimerService TimerService;

    public ScreenInputWrapper(
        MacroProcessor processor,
        MouseSendInputService mouseSendInputService,
        TimerService timerService,
        IOptions<AdbInputOptions> options) : base(processor)
    {
        MouseSendInputService = mouseSendInputService;
        TimerService = timerService;
        AdbDefaultOptions = options.Value;
    }

    public Point Tap(PositionToken position, HybridInputOptions? options = null)
    {
        var pointOnWorkspace = MouseSendInputService.MoveTo(position, options: ToMouseInputOptions(options));
        MouseSendInputService.Click(MouseButtons.Left, options: ToMouseInputOptions(options));
        return pointOnWorkspace;
    }

    public Point LongTap(PositionToken position, HybridInputOptions? options = null)
    {
        var pointOnWorkspace = MouseSendInputService.MoveTo(position, options: ToMouseInputOptions(options));
        var duration = AdbDefaultOptions?.LongPressTime ?? TimeSpanRange.FromMilliseconds(3000, 3000);
        TimerService.Delay(new RangeDelay(duration));
        MouseSendInputService.Click(MouseButtons.Left, options: ToMouseInputOptions(options));
        return pointOnWorkspace;
    }

    public Point Swipe(PositionToken beginPosition, PositionToken endPosition, HybridInputOptions? options = null)
    {
        var beginPointOnWorkspace = MouseSendInputService.MoveTo(beginPosition, options: ToMouseInputOptions(options));
        MouseSendInputService.Down(MouseButtons.Left);
        var endPointOnWorkspace = MouseSendInputService.Move(new PrecisePoint(beginPointOnWorkspace), endPosition, new MouseInputOptions()
        {
            Motion = AdbDefaultOptions.MovingMotion ?? MouseMoveMotion.Linear,
            Offset = options?.Offset,
        });
        MouseSendInputService.Up(MouseButtons.Left, options: ToMouseInputOptions(options));
        return endPointOnWorkspace;
    }

    public Point GetTargetPoint(PositionToken position, HybridInputOptions? options = null)
    {
        return MouseSendInputService.GetTargetPoint(position, options: ToMouseInputOptions(options)).ToWorkspace;
    }

    private static MouseInputOptions? ToMouseInputOptions(HybridInputOptions? options)
    {
        if (options is null)
        {
            return null;
        }

        return new MouseInputOptions()
        {
            Offset = options?.Offset
        };
    }
}
