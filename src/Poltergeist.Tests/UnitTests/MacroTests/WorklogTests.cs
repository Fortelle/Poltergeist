using System.Text.Json;
using Poltergeist.Automations.Components.Worklogs;
using Poltergeist.Automations.Processors;

namespace Poltergeist.Tests.UnitTests.MacroTests;

[TestClass]
public class WorklogTests
{
    private static MacroWorklogEntry[] ReadFile(string filepath)
    {
        var entries = File.ReadAllLines(filepath)
            .Where(x => x.Length > 0)
            .Select(x => JsonSerializer.Deserialize<MacroWorklogEntry>(x)!)
            .ToArray();
        return entries;
    }

    [TestMethod]
    public void TestAdd()
    {
        const int repeat = 3;

        var macro = new TestMacro("worklog_test1")
        {
            Execute = processor =>
            {
                var index = processor.Environments.Get<int>("index");
                var worklogService = processor.GetService<WorklogService>();
                worklogService.Add($"{index}");

                var history = worklogService.ReadHistory().ToArray();
                processor.OutputStorage.Add("worklog", history);
            },
        };

        var privateFolder = Path.Combine(PoltergeistApplication.Paths.DocumentDataFolder, "Tests", macro.Key);
        var worklogFilepath = Path.Combine(privateFolder, WorklogService.WorklogFilename);

        if (File.Exists(worklogFilepath))
        {
            File.Delete(worklogFilepath);
        }

        for (var i = 0; i < repeat; i++)
        {
            var args = new MacroProcessorArguments()
            {
                Environments = new()
                {
                    {"index", i},
                    {"private_folder", privateFolder},
                },
            };
            var result = MacroProcessor.Execute(macro, args);
            Assert.IsTrue(result.IsSuccess);

            var entries = result.Outputs.Get<MacroWorklogEntry[]>("worklog");
            Assert.HasCount(i + 1, entries);
            Assert.AreEqual($"{i}", entries[^1].Data.Description);
        }
    }

    [TestMethod]
    public void TestAddMultiple()
    {
        const int repeat = 3;

        var macro = new TestMacro("worklog_test2")
        {
            Execute = processor =>
            {
                var index = processor.Environments.Get<int>("index");
                var WorklogService = processor.GetService<WorklogService>();
                WorklogService.Add($"{repeat * index + 0}");
                WorklogService.Add($"{repeat * index + 1}");
                WorklogService.Add($"{repeat * index + 2}");
            },
        };

        var privateFolder = Path.Combine(PoltergeistApplication.Paths.DocumentDataFolder, "Tests", macro.Key);
        var worklogFilepath = Path.Combine(privateFolder, WorklogService.WorklogFilename);

        if (File.Exists(worklogFilepath))
        {
            File.Delete(worklogFilepath);
        }

        for (var i = 0; i < 3; i++)
        {
            var args = new MacroProcessorArguments()
            {
                Environments = new()
                {
                    {"index", i},
                    {"private_folder", privateFolder},
                },
            };
            var result = MacroProcessor.Execute(macro, args);
            Assert.IsTrue(result.IsSuccess);
        }

        var entries = ReadFile(worklogFilepath);
        Assert.AreEqual(string.Join("", Enumerable.Range(0, repeat * 3)), string.Join("", entries.Select(x => x.Data.Description)));
    }

    [TestMethod]
    public void TestIncognitoMode()
    {
        var macro = new TestMacro("worklog_test3")
        {
            Execute = processor =>
            {
                var description = processor.Environments.Get<string>("worklog_description");
                processor.GetService<WorklogService>().Add(description);
            },
        };

        var privateFolder = Path.Combine(PoltergeistApplication.Paths.DocumentDataFolder, "Tests", macro.Key);
        var worklogFilepath = Path.Combine(privateFolder, WorklogService.WorklogFilename);

        if (File.Exists(worklogFilepath))
        {
            File.Delete(worklogFilepath);
        }

        {
            var args = new MacroProcessorArguments()
            {
                Environments = new()
                {
                    {"worklog_description", $"0"},
                    {"private_folder", privateFolder},
                    {IncognitoModeExtensions.EnvironmentEntry.Key, true},
                },
            };
            var result = MacroProcessor.Execute(macro, args);
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(File.Exists(worklogFilepath));
        }

        {
            var args = new MacroProcessorArguments()
            {
                Environments = new()
                {
                    {"worklog_description", $"1"},
                    {"private_folder", privateFolder},
                },
            };
            var result = MacroProcessor.Execute(macro, args);
            Assert.IsTrue(result.IsSuccess);
            Assert.IsTrue(File.Exists(worklogFilepath));
        }

        {
            var args = new MacroProcessorArguments()
            {
                Environments = new()
                {
                    {"worklog_description", $"2"},
                    {"private_folder", privateFolder},
                    {IncognitoModeExtensions.EnvironmentEntry.Key, true},
                },
            };
            var result = MacroProcessor.Execute(macro, args);
            Assert.IsTrue(result.IsSuccess);
            var entries = ReadFile(worklogFilepath);
            Assert.HasCount(1, entries);
            Assert.AreEqual($"1", entries[^1].Data.Description);
        }
    }
}
