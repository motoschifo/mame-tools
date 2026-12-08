#nullable enable
namespace ArcadeDatabaseSdk.Net48.Common;

using System;
using System.Collections.Generic;

public static class MameMachineEntityTypeExtensions
{
    // Single source of truth for entity codes
    private static readonly Dictionary<MameMachineEntityType, string> _entityCodes = new()
        {
            { MameMachineEntityType.IconImage, "icon" },
            { MameMachineEntityType.ArtworkImage, "artwork" },
            { MameMachineEntityType.ArtworkPreviewImage, "artwork-preview" },
            { MameMachineEntityType.BezelImage, "bezel" },
            { MameMachineEntityType.BossImage, "boss" },
            { MameMachineEntityType.CabinetImage, "cabinet" },
            { MameMachineEntityType.CpanelImage, "cpanel" },
            { MameMachineEntityType.FlyerImage, "flyer" },
            { MameMachineEntityType.IngameImage, "ingame" },
            { MameMachineEntityType.IngamePreviewImage, "ingame-preview" },
            { MameMachineEntityType.HowtoImage, "howto" },
            { MameMachineEntityType.LogoImage, "logo" },
            { MameMachineEntityType.MarqueeImage, "marquee" },
            { MameMachineEntityType.PcbImage, "pcb" },
            { MameMachineEntityType.BoxImage, "box" },
            { MameMachineEntityType.ScoreImage, "score" },
            { MameMachineEntityType.SelectImage, "select" },
            { MameMachineEntityType.DecalImage, "decal" },
            { MameMachineEntityType.TitleImage, "title" },
            { MameMachineEntityType.TitlePreviewImage, "title-preview" },
            { MameMachineEntityType.VersusImage, "versus" },
            { MameMachineEntityType.GameoverImage, "gameover" },
            { MameMachineEntityType.EndImage, "end" },
            { MameMachineEntityType.CoverImage, "cover" },
            { MameMachineEntityType.WarningImage, "warning" },
            { MameMachineEntityType.ManualImage, "manual" },
            { MameMachineEntityType.ManualPreviewImage, "manual-preview" },
            { MameMachineEntityType.GuideImage, "guide" },
            { MameMachineEntityType.GuidePreviewImage, "guide-preview" },
            { MameMachineEntityType.Video, "video" },
            { MameMachineEntityType.VideoHd, "video-hd" },
            { MameMachineEntityType.Xml, "xml" },
        };

    public static string GetCode(this MameMachineEntityType type)
    {
        if (_entityCodes.TryGetValue(type, out var code))
            return code;
        throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown entity type");
    }

    public static bool TryParseCode(string code, out MameMachineEntityType type)
    {
        foreach (var item in _entityCodes)
        {
            if (string.Equals(item.Value, code, StringComparison.Ordinal))
            {
                type = item.Key;
                return true;
            }
        }
        type = default;
        return false;
    }
}