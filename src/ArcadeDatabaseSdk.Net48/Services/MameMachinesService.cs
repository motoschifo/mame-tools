#nullable enable
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ArcadeDatabaseSdk.Net48.Common;

namespace ArcadeDatabaseSdk.Net48.Services;

public static class MameMachinesService
{
    public static async Task<Stream> GetMediaStreamAsync(
        string romset,
        MameMachineEntityType mediaType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(romset))
            throw new ArgumentException("Romset cannot be null or whitespace", nameof(romset));

        var url = BuildMediaFileUrl(romset, mediaType);
        return await HttpClientReader.GetFileAsync(url, cancellationToken: cancellationToken);
    }

    private static string BuildMediaFileUrl(string romset, MameMachineEntityType mediaType)
    {
        return $"{Constants.MediaUrl}/mame/machines/{romset}/{mediaType.GetCode()}";
    }
}
