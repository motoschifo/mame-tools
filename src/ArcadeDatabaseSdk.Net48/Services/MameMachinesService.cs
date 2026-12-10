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

        var result = new Dictionary<MameMachineEntityType, MediaFileInfo>();
        using var reader = new StreamReader(content);
        string? line;

        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Server format: SHA1  yyyy-MM-ddTHH:mm:ssZ  entity  romset  extension
            // Double space separates each column
            var firstSep = line.IndexOf("  ", StringComparison.Ordinal);
            if (firstSep != 40)
                continue;   // Invalid files catalog line

            var sha1 = line.Substring(0, 40);
            if (!_sha1Regex.IsMatch(sha1))
                continue;   // Invalid SHA1

            var rest = line.Substring(firstSep + 2);

            // Second double space separates date from entity
            var secondSep = rest.IndexOf("  ", StringComparison.Ordinal);
            if (secondSep < 0)
                continue;   // Missing date separator

            var dateStr = rest.Substring(0, secondSep);
            var rest2 = rest.Substring(secondSep + 2);

            // Third double space separates entity from romset
            var thirdSep = rest2.IndexOf("  ", StringComparison.Ordinal);
            if (thirdSep < 0)
                continue;   // Missing entity separator

            var entity = rest2.Substring(0, thirdSep);
            var rest3 = rest2.Substring(thirdSep + 2);

            // Fourth double space separates romset from extension
            var fourthSep = rest3.IndexOf("  ", StringComparison.Ordinal);
            if (fourthSep < 0)
                continue;   // Missing romset separator

            var romsetName = rest3.Substring(0, fourthSep);
            var extension = rest3.Substring(fourthSep + 2);

            DateTime? date = null;
            if (!string.IsNullOrWhiteSpace(dateStr) && DateTime.TryParse(dateStr, out var dt))
                date = dt;

            // Resolve media type via GetCode()
            if (!MameMachineEntityTypeExtensions.TryParseCode(entity, out var entityType))
                continue;   // Missing media type

            if (result.ContainsKey(entityType))
                continue;   // Duplicate media entity

            result.Add(entityType, new MediaFileInfo
            {
                Sha1 = sha1,
                Date = date,
                Entity = entity,
                Romset = romsetName,
                Extension = extension
            });
        }
        return new FilesApiResult()
        {
            MediaTypes = result,
        };
    }

}
