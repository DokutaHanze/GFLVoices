using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Servers;
using System.Collections;
using System.Reflection;
using Range = SemanticVersioning.Range;

namespace GFLVoices;

public record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.dandy.gflvoices";
    public override string Name { get; init; } = "GFLVoices";
    public override string Author { get; init; } = "Dandy";
    public override SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public override Range SptVersion { get; init; } = new("~4.0.1");
    public override string License { get; init; } = "MIT";
    public override bool? IsBundleMod { get; init; } = true;
    public override Dictionary<string, Range>? ModDependencies { get; init; } = new()
    {
        { "com.wtt.commonlib", new Range("~2.0.0") }
    };
    public override string? Url { get; init; }
    public override List<string>? Contributors { get; init; }
    public override List<string>? Incompatibilities { get; init; }
}

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 2)]
public class GFLVoices(
    WTTServerCommonLib.WTTServerCommonLib wttCommon,
    DatabaseServer databaseServer
) : IOnLoad
{
    // Customization item ID (outer key in db/CustomVoices/female_pmc.json).
    private const string VoiceId = "690de7656fed179852fba257";

    // Bot type files under bots/types/ (no extension).
    private static readonly string[] BotTypes = ["pmcusec"];

    // Weight in the USEC voice pool (~1.25% spawn chance).
    private const int BotVoiceWeight = 476;

    public async Task OnLoad()
    {
        var assembly = Assembly.GetExecutingAssembly();
        await wttCommon.CustomVoiceService.CreateCustomVoices(assembly);

        AddVoiceToBotPool();
    }

    // Bots/BotType/Appearance expose no public indexer, so reach the Voice dictionary
    // by reflection.
    private void AddVoiceToBotPool()
    {
        try
        {
            var botsObj = (object?)databaseServer.GetTables()?.Bots;
            if (botsObj is null) return;

            var internalDict = FindDictionary(botsObj);
            if (internalDict is null) return;

            foreach (var botTypeName in BotTypes)
            {
                if (!internalDict.Contains(botTypeName)) continue;

                var botObj = internalDict[botTypeName];
                if (botObj is null) continue;

                var appearance = GetProp(botObj, "Appearance");
                if (appearance is null) continue;

                var voice = GetProp(appearance, "Voice") as IDictionary;
                if (voice is null) continue;

                voice[VoiceId] = BotVoiceWeight;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[GFLVoice] AddVoiceToBotPool failed: {ex.Message}");
        }
    }

    private static IDictionary? FindDictionary(object obj)
    {
        foreach (var field in obj.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
        {
            var val = field.GetValue(obj);
            if (val is IDictionary dict && dict.Count > 0)
                return dict;
        }
        return null;
    }

    private static object? GetProp(object obj, string name) =>
        obj.GetType().GetProperty(name)?.GetValue(obj);
}