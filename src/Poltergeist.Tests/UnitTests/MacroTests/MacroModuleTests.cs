using Poltergeist.Automations.Components.Hooks;
using Poltergeist.Automations.Macros;
using Poltergeist.Automations.Modules;
using Poltergeist.Automations.Processors;
using Poltergeist.Automations.Structures.Parameters;

namespace Poltergeist.Tests.UnitTests.MacroTests;

[TestClass]
public class MacroModuleTests
{
    private class TestModule(bool canInstall, bool canActivate) : MacroModule
    {
        public override bool CanInstall(IMacroInformation macro)
        {
            return canInstall;
        }

        public override bool CanActivate(IMacroProcessorInformation processor)
        {
            return canActivate;
        }

        public override void OnMacroInitialized(IMacroInformation macro)
        {
            macro.OptionDefinitions.Add(new BoolOption("is_OnMacroInitialized_called", true));
        }

        [MacroHook]
        public static void OnProcessorStartup(IMacroProcessorShared processor, ProcessorStartupHook hook)
        {
            processor.OutputStorage.Add("is_OnProcessorStartup_called", true);
        }
    }

    [TestMethod]
    public void TestModule_OnMacroInitialized()
    {
        var macro = new TestMacro()
        {
            Modules =
            {
                new TestModule(canInstall: true, canActivate: true),
            },
        };

        Assert.IsFalse(macro.OptionDefinitions.Contains("is_OnMacroInitialized_called"));

        ((IMacroBase)macro).Initialize();

        Assert.IsTrue(macro.OptionDefinitions.Contains("is_OnMacroInitialized_called"));
    }

    [TestMethod]
    public void TestModule_CanInstall()
    {
        var macro = new TestMacro()
        {
            Modules =
            {
                new TestModule(canInstall: false, canActivate: true),
            },
        };

        Assert.IsFalse(macro.OptionDefinitions.Contains("is_OnMacroInitialized_called"));

        ((IMacroBase)macro).Initialize();

        Assert.IsFalse(macro.OptionDefinitions.Contains("is_OnMacroInitialized_called"));

        var result = MacroProcessor.Execute(macro);

        Assert.IsFalse(result.Outputs.ContainsKey("is_OnProcessorStartup_called"));
    }

    [TestMethod]
    public void TestModule_RegisterHooks()
    {
        var macro = new TestMacro()
        {
            Modules =
            {
                new TestModule(canInstall: true, canActivate: true),
            },
        };

        var result = MacroProcessor.Execute(macro);

        Assert.IsTrue(result.Outputs.ContainsKey("is_OnProcessorStartup_called"));
    }

    [TestMethod]
    public void TestModule_CanActivate()
    {
        var macro = new TestMacro()
        {
            Modules =
            {
                new TestModule(canInstall: true, canActivate: false),
            },
        };

        Assert.IsFalse(macro.OptionDefinitions.Contains("is_OnMacroInitialized_called"));

        ((IMacroBase)macro).Initialize();

        Assert.IsTrue(macro.OptionDefinitions.Contains("is_OnMacroInitialized_called"));

        var result = MacroProcessor.Execute(macro);

        Assert.IsFalse(result.Outputs.ContainsKey("is_OnProcessorStartup_called"));
    }
}
