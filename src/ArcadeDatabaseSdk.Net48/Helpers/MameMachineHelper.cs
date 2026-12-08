#nullable enable
using System.Text.RegularExpressions;

namespace ArcadeDatabaseSdk.Net48.Helpers;

public static class MameMachineHelper
{
    private static readonly Regex _romsetRegex = new(@"\A[a-zA-Z0-9_-]{1,50}\z", RegexOptions.Compiled);

    public static bool ValidateRomset(string? romset)
    {
        var name = romset?.Trim() ?? string.Empty;
        return _romsetRegex.IsMatch(name);
    }
}