using System.Drawing;
using Microsoft.Extensions.Options;
using Poltergeist.Android.Adb;
using Poltergeist.Automations.Processors;
using Poltergeist.Automations.Services;
using Poltergeist.Automations.Utilities.Windows;
using Poltergeist.Operations.Inputting;
using Poltergeist.Operations.Timers;

namespace Poltergeist.Android.HybridEmulators;

public class WindowInputWrapper : MacroService, IHybridInputService
{
    public MouseSendMessageService MouseSendMessageService { get; }
    private readonly AdbInputOptions AdbDefaultOptions;
    private readonly TimerService TimerService;

    public WindowInputWrapper(
        MacroProcessor processor,
        MouseSendMessageService mouseSendMessageService,
        TimerService timerService,
        IOptions<AdbInputOptions> options) : base(processor)
    {
        MouseSendMessageService = mouseSendMessageService;
        TimerService = timerService;
        AdbDefaultOptions = options.Value;
    }

    public Point Tap(PositionToken position, HybridInputOptions? options = null)
    {
        return MouseSendMessageService.Click(position, MouseButtons.Left, options: ToMouseInputOptions(options));
    }

    public Point LongTap(PositionToken position, HybridInputOptions? options = null)
    {
        var pointOnWorkspace = MouseSendMessageService.Down(position, MouseButtons.Left, options: ToMouseInputOptions(options));
        var duration = AdbDefaultOptions?.LongPressTime ?? TimeSpanRange.FromMilliseconds(3000, 3000);
        TimerService.Delay(new RangeDelay(duration));
        return MouseSendMessageService.Up(new PrecisePoint(pointOnWorkspace), MouseButtons.Left, options: ToMouseInputOptions(options));
    }

    public Point Swipe(PositionToken beginPosition, PositionToken endPosition, HybridInputOptions? options = null)
    {
        var beginPointOnWorkspace = MouseSendMessageService.Down(beginPosition, MouseButtons.Left, options: ToMouseInputOptions(options));
        var endPointOnWorkspace = MouseSendMessageService.Move(new PrecisePoint(beginPointOnWorkspace), endPosition, MouseButtons.Left, options: new MouseInputOptions()
        {
            Motion = AdbDefaultOptions.MovingMotion ?? MouseMoveMotion.Linear,
            Offset = options?.Offset
        });
        return MouseSendMessageService.Up(new PrecisePoint(endPointOnWorkspace), MouseButtons.Left, options: ToMouseInputOptions(options));
    }

    public Point GetTargetPoint(PositionToken position, HybridInputOptions? options = null)
    {
        return MouseSendMessageService.GetTargetPoint(position, options: ToMouseInputOptions(options)).ToWorkspace;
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
