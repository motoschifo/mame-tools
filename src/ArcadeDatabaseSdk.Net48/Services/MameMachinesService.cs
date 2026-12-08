#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ArcadeDatabaseSdk.Net48.Common;
using ArcadeDatabaseSdk.Net48.Helpers;
using ArcadeDatabaseSdk.Net48.Services.MameMachines;

namespace ArcadeDatabaseSdk.Net48.Services;

public static class MameMachinesService
{
    public static async Task<Stream> GetMediaStreamAsync(
        string romset,
        MameMachineEntityType mediaType,
        CancellationToken cancellationToken = default)
    {
        if (!MameMachineHelper.ValidateRomset(romset))
            throw new ArgumentException("Missing or invalid romset", nameof(romset));

        var url = BuildMediaFileUrl(romset, mediaType);
        return await HttpClientReader.GetFileAsync(url, cancellationToken: cancellationToken);
    }

    private static string BuildMediaFileUrl(string romset, MameMachineEntityType mediaType)
    {
        return $"{Constants.MediaUrl}/mame/machines/{romset}/{mediaType.GetCode()}";
    }

    private static readonly Regex _sha1Regex = new(@"\A[0-9a-fA-F]{40}\z", RegexOptions.Compiled);

    public static async Task<FilesApiResult> GetFilesCatalogAsync(string romset, CancellationToken cancellationToken = default)
    {
        if (!MameMachineHelper.ValidateRomset(romset))
            throw new ArgumentException("Missing or invalid romset", nameof(romset));
        var url = $"{Constants.MameMachinesApiUrl}/{romset}/files";

        var content = await HttpClientReader.GetFileAsync(url, cancellationToken: cancellationToken);

        var result = new Dictionary<MameMachineEntityType, string>();
        using var reader = new StreamReader(content);
        string? line;

        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // SHA1 + double spaces + entity/romset.ext
            var separator = line.IndexOf("  ", StringComparison.Ordinal);
            if (separator != 40)
                continue;   // Invalid files catalog line

            var sha1 = line.Substring(0, 40);
            var file = line.Substring(separator + 2);

            if (!_sha1Regex.IsMatch(sha1))
                continue;   // Invalid SHA1

            // Entity and name
            var slash = file.IndexOf('/');
            if (slash <= 0 || slash != file.LastIndexOf('/'))
                continue;   // Invalid media path");

            var entityCode = file.Substring(0, slash);
            var filename = file.Substring(slash + 1);

            // Verify romset name
            if (!filename.StartsWith(romset + ".", StringComparison.OrdinalIgnoreCase))
                continue;   // Invalid media filename

            // Ricerca il tipo tramite GetCode()
            if (!MameMachineEntityTypeExtensions.TryParseCode(entityCode, out var entityType))
                continue;   // Missing media type

            if (result.ContainsKey(entityType))
                continue;   // Duplicate media entity

            result.Add(entityType, sha1);
        }
        return new FilesApiResult()
        {
            MediaTypes = result,
        };
    }

}
