using System.Reflection;
using Poltergeist.Automations.Components.Hooks;
using Poltergeist.Automations.Modules;
using Poltergeist.Automations.Processors;
using Poltergeist.Automations.Structures;
using Poltergeist.Automations.Structures.Parameters;
using Poltergeist.Automations.Utilities;

namespace Poltergeist.Automations.Macros.Loops;

public class LoopConfiguralizationModule : MacroModule
{
    public static readonly EnumOption<LoopPattern> PatternDefinition = new("loop-pattern", LoopPattern.Once)
    {
        DisplayLabel = LocalizationUtil.Localize("Loops_Option_Pattern"),
        Category = LocalizationUtil.Localize("Loops_Category"),
        GetText = x => LocalizationUtil.Localize($"Loops_Option_Pattern_{x}"),
    };

    public static readonly OptionDefinition<int> CountDefinition = new("loop-count", 1)
    {
        DisplayLabel = LocalizationUtil.Localize("Loops_Option_Count"),
        Category = LocalizationUtil.Localize("Loops_Category"),
        Parent = PatternDefinition.Key,
    };

    public static readonly OptionDefinition<TimeOnly> DurationDefinition = new("loop-duration")
    {
        DisplayLabel = LocalizationUtil.Localize("Loops_Option_Duration"),
        Category = LocalizationUtil.Localize("Loops_Category"),
        Parent = PatternDefinition.Key,
    };

    public static readonly StatisticDefinition<int> TotalIterationDefinition = new("loop_total_iterations")
    {
        DisplayLabel = LocalizationUtil.Localize("Statistic_TotalIterationCount"),
        TargetKey = LoopService.CompletedIterationsDefinition.Key,
        Update = (total, next) => total + next,
    };

    public override bool CanInstall(IMacroInformation macro)
    {
        return macro.GetType().GetCustomAttribute<DisableLoopConfiguralizationAttribute>() is null;
    }

    public override void OnMacroInitialized(IMacroInformation macro)
    {
        base.OnMacroInitialized(macro);

        macro.OptionDefinitions.Add(PatternDefinition);

        macro.OptionDefinitions.Add(CountDefinition);

        macro.OptionDefinitions.Add(DurationDefinition);

        macro.Interventions.Add(new ProcessorIntervention()
        {
            Key = "stop_after_current",
            Title = LocalizationUtil.Localize("Loops_StopAfterCurrent_Title"),
            Icon = new GlyphIcon("\uE71A"),
            Description = LocalizationUtil.Localize("Loops_StopAfterCurrent_Description"),
            Message = LocalizationUtil.Localize("Loops_StopAfterCurrent_Message"),
            Variables =
            [
                LoopService.StopAfterCurrentDefinition.WithValue(true),
            ],
        });
    }

    [MacroHook]
    public static void OnLoopSetup(IMacroProcessorShared processor, LoopSetupHook hooks)
    {
        hooks.Pattern = processor.Options.GetValueOrDefault(PatternDefinition, LoopPattern.Once);
        hooks.MaxIterations = processor.Options.GetValueOrDefault(CountDefinition, 0);
        hooks.MaxDuration = processor.Options.GetValueOrDefault(DurationDefinition).ToTimeSpan();
    }

    [MacroHook]
    public static void OnProcessorCompleted(IMacroProcessorShared processor, ProcessorCompletedHook hooks)
    {
        var iterations = processor.SessionStorage.GetValueOrDefault(LoopService.CompletedIterationsDefinition, 0);
        processor.Report.TryAdd(ProcessorResult.CommentDefinition, LocalizationUtil.Localize("Loops_Comment", iterations));
    }
}
