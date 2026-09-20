using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Common.Models.Logging;
using System.Reflection;
using WTTServerCommonLib;
using Range = SemanticVersioning.Range;

namespace GFLVoices;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.dandy.gflvoices";
    public string Name { get; init; } = "GFLVoices";
    public string Author { get; init; } = "Dandy";

    public SemanticVersioning.Version Version { get; init; } = new("2.2.0");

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

[Injectable(TypePriority = OnLoadOrder.GameCallbacks + 2)]
public class GFLVoices(
    WTTServerCommonLib.WTTServerCommonLib wttCommon,
    BotTable botTable,
    ISptLogger<GFLVoices> logger
) : IOnLoad
{

    private const double UsecGflChancePercent = 50d;
    private const double BearGflChancePercent = 50d;

    private static readonly string[] UsecVoiceIds =
    [
        "690de7656fed179852fba257", // Robella
        "6a2d72e18b8b496b1d708b0b", // Florence
        "6a2ec5bd91bbc75a2c421309", // Andoris
        "6a2ec5c991bbc75a2c42130a", // Balthilde
        "6a2ec5cf91bbc75a2c42130d", // Basti
        "6a2ec5db91bbc75a2c42130e", // Belka
        "6a2ec5e191bbc75a2c421310", // Centaureissi
        "6a2ec5f391bbc75a2c421312", // Cheeta
        "6a2ec60391bbc75a2c421314", // Cheyanne
        "6a2ec60891bbc75a2c421316", // Colphne
        "6a2ec61891bbc75a2c42131d", // Faye
        "6a2ec62491bbc75a2c421324", // Harpsy
        "6a2ec62891bbc75a2c421327", // Helen
        "6a2ec63191bbc75a2c42132c", // Klukai
        "6a2ec63591bbc75a2c42132f", // Krolik
        "6a2ec63f91bbc75a2c421335", // Lainie
        "6a2ec64791bbc75a2c421338", // Lenna
        "6a2ec64b91bbc75a2c42133b", // Leva
        "6a2ec65291bbc75a2c42133d", // Lewis
        "6a2ec65691bbc75a2c421340", // Lind
        "6a2ec65a91bbc75a2c421342", // Littara
        "6a2ec66291bbc75a2c421348", // Loreley
        "6a2ec66691bbc75a2c42134b", // Lotta
        "6a2ec66a91bbc75a2c42134e", // Makiatto
        "6a2ec66e91bbc75a2c421351", // Mechty
        "6a2ec67a91bbc75a2c421359", // Nemesis
        "6a2ec68c91bbc75a2c421365", // Peri
        "6a2ec69791bbc75a2c42136b", // Phaetusa
        "6a2ec6a691bbc75a2c421372", // Sabrina
        "6a2ec6a991bbc75a2c421375", // Sakura
        "6a2ec6ad91bbc75a2c421378", // Sextans
        "6a2ec6b191bbc75a2c42137b", // Sharkry
        "6a2ec6b791bbc75a2c42137e", // Springfield
        "6a2ec6bb91bbc75a2c421380", // Suomi
        "6a2ec6bf91bbc75a2c421382", // Tololo
        "6a2ec6c491bbc75a2c421385", // Ullrid
        "6a2ec6c991bbc75a2c421388", // Vector
        "6a2ec6d591bbc75a2c421391", // Yoohee
        "6aa2c37dd590ef30a827f005", // Soppo
        "6aa2c3a8d590ef30a827f006" // Welrod
    ];

    private static readonly string[] BearVoiceIds =
    [
        "6a2bdf4ecce32aaa70257565", // Alva
        "6a2ec60e91bbc75a2c421318", // Daiyan
        "6a2ec61391bbc75a2c42131b", // Dushevnaya
        "6a2ec61891bbc75a2c42131d", // Faye
        "6a2ec61d91bbc75a2c421321", // Groza
        "6a2ec62c91bbc75a2c421329", // Jiangyu
        "6a2ec63591bbc75a2c42132f", // Krolik
        "6a2ec63a91bbc75a2c421332", // Ksenia
        "6a2ec65e91bbc75a2c421345", // Liushih
        "6a2ec67291bbc75a2c421353", // Mosin
        "6a2ec67691bbc75a2c421356", // Nagant
        "6a2ec67f91bbc75a2c42135c", // Nikketa
        "6a2ec68491bbc75a2c42135f", // Ots
        "6a2ec68891bbc75a2c421362", // Papasha
        "6a2ec69391bbc75a2c421368", // Peritya
        "6a2ec69791bbc75a2c42136b", // Phaetusa
        "6a2ec69c91bbc75a2c42136d", // Qiongjiu
        "6a2ec6a191bbc75a2c421370", // Qiuhua
        "6a2ec6a991bbc75a2c421375", // Sakura
        "6a2ec6ad91bbc75a2c421378", // Sextans
        "6a2ec6bb91bbc75a2c421380", // Suomi
        "6a2ec6bf91bbc75a2c421382", // Tololo
        "6a2ec6c491bbc75a2c421385", // Ullrid
        "6a2ec6cd91bbc75a2c42138b", // Vepley
        "6a2ec6d191bbc75a2c42138e", // Voymastina
        "6a2ec6da91bbc75a2c421394" // Zhaohui
    ];


    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();

        await wttCommon.CustomVoiceService.CreateCustomVoices(assembly);

        AddGflVoicesToBotPool(
            botTypeName: "usec",
            voiceIds: UsecVoiceIds,
            chancePercent: UsecGflChancePercent
        );

        AddGflVoicesToBotPool(
            botTypeName: "bear",
            voiceIds: BearVoiceIds,
            chancePercent: BearGflChancePercent
        );
    }


    private void AddGflVoicesToBotPool(
        string botTypeName,
        IReadOnlyCollection<string> voiceIds,
        double chancePercent)
    {

        var share = Math.Clamp(chancePercent, 0d, 95d) / 100d;

        if (share <= 0d)
        {
            logger.Info(
                $"[GFLVoices] {botTypeName}: GFL chance is 0% - keeping vanilla voices."
            );
            return;
        }

        if (voiceIds.Count == 0)
        {
            logger.Warning(
                $"[GFLVoices] {botTypeName}: no GFL voice IDs were configured."
            );
            return;
        }

        if (!botTable.Types.TryGetValue(botTypeName, out var botType))
        {
            logger.Warning(
                $"[GFLVoices] bot type '{botTypeName}' was not found in the database."
            );
            return;
        }

        var voicePool = botType?.BotAppearance?.Voice;

        if (voicePool is null)
        {
            logger.Warning(
                $"[GFLVoices] bot type '{botTypeName}' has no voice pool."
            );
            return;
        }

        foreach (var id in voiceIds)
        {
            voicePool.Remove(new MongoId(id));
        }

        var vanillaTotal = voicePool.Values.Sum();

        if (vanillaTotal <= 0d)
        {
            logger.Warning(
                $"[GFLVoices] {botTypeName}: existing voice pool has no weight."
            );
            return;
        }

        var desiredGflTotal =
            vanillaTotal * share / (1d - share);

        var weightPerVoice = desiredGflTotal / voiceIds.Count;

        foreach (var id in voiceIds)
        {
            voicePool[new MongoId(id)] = weightPerVoice;
        }

        var actualGflTotal = weightPerVoice * voiceIds.Count;

        var actualPercent =
            actualGflTotal /
            (vanillaTotal + actualGflTotal) *
            100d;


        logger.Success(
            $"[GFLVoices] {botTypeName}: " +
            $"{voiceIds.Count} GFL voices, " +
            $"{weightPerVoice:F3} weight each, " +
            $"{actualPercent:F1}% GFL / " +
            $"{100d - actualPercent:F1}% vanilla."
        );
    }
}