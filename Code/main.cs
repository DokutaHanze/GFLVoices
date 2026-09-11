using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using System.Reflection;
using WTTServerCommonLib;
using Range = SemanticVersioning.Range;

namespace FGOC;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.dandy.gflvoices";
    public string Name { get; init; } = "GFLVoices";
    public string Author { get; init; } = "Dandy";

    public SemanticVersioning.Version Version { get; init; } = new("2.1.1");

    public Range SptVersion { get; init; } = new("~4.1.0");

    public string License { get; init; } = "MIT";

    public Dictionary<string, Range>? ModDependencies { get; init; } = new()
    {
        { "com.wtt.commonlib", new Range("~3.0.0") }
    };

    public string? Url { get; init; }
    public List<string>? Contributors { get; init; }
    public List<string>? Incompatibilities { get; init; }

    public bool HasPrepatcher { get; init; } = false;
}

[Injectable(TypePriority = OnLoadOrder.PostLoad + 2)]
public class FGOC(
    WTTServerCommonLib.WTTServerCommonLib wttCommon
) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();

        await wttCommon.CustomVoiceService.CreateCustomVoices(assembly);
    }
}