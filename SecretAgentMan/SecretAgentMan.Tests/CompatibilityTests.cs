using BroncoSettingsParser;
using BroncoSettingsParser.ResponseModel;
using BroncoSettingsParser.ValueParsers.DefaultParsers;
using FantasyGameNameGenerator;

namespace SecretAgentMan.Tests;

[TestClass]
public sealed class CompatibilityTests
{
    [TestMethod]
    public void IncludedParserPreservesCommentsWhitespaceAndMissingValues()
    {
        var source = string.Join(Environment.NewLine,
            "<<<Begin:Setting:Rooms>>>", "/* ignored */ Alpha;   Beta /* ignored */",
            "Gamma", "<<<End:Setting>>>");
        var result = new Parser(source).Parse();
        Assert.AreEqual(Status.Success, result.Status);
        Assert.AreEqual("Alpha; Beta Gamma", result.Settings.GetValue("Rooms"));
        Assert.IsNull(result.Settings.TryGetValue("Missing"));
        Assert.IsFalse(result.Settings.HasSetting("Missing"));
        CollectionAssert.AreEqual(new[] { "a", "b" },
            (string[])new CommaSeparatedStringListParser().Parse(" a, ,b,,"));
    }

    [TestMethod]
    public void IncludedGeneratorProducesUniqueNamesForLaterLevels()
    {
        var generator = new NameGenerator();
        var names = Enumerable.Range(0, 100).Select(_ => generator.GenerateName()).ToArray();
        Assert.IsTrue(names.All(name => !string.IsNullOrWhiteSpace(name)));
        Assert.AreEqual(names.Length, names.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        var level = SecretAgentMan.Scenes.Rooms.LevelConfiguration.Load(3, _ => null, new Random(123));
        Assert.IsTrue(level.Names.All(name => !string.IsNullOrWhiteSpace(name)));
        Assert.HasCount(10, level.Names);
    }
}
