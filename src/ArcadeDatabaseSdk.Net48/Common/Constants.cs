#nullable enable
namespace ArcadeDatabaseSdk.Net48.Common;

public class Constants
{
    public const string HomePage = "https://adb.arcadeitalia.net";
    public const string ApiUrl = $"https://adb.arcadeitalia.net/api";
    public const string MediaUrl = $"https://adb.arcadeitalia.net/media";

    // API
    public const string MameApiUrl = $"{ApiUrl}/mame";
    public const string MameMachinesApiUrl = $"{ApiUrl}/mame/machines";
    public const string ClassificationsApiUrl = $"{ApiUrl}/classifications";
    public const string SystemsApiUrl = $"{ApiUrl}/emulators";

    // LEGACY / DEPRECATED
    public const string LegacyServiceDownloadUrl = $"https://adb.arcadeitalia.net/download_file.php";
}
