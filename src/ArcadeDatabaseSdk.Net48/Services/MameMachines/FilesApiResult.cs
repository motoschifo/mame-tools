#nullable enable
using System;
using System.Collections.Generic;
using ArcadeDatabaseSdk.Net48.Common;

namespace ArcadeDatabaseSdk.Net48.Services.MameMachines;

/// <summary>
/// Information about a single media file returned by the /files catalog.
/// </summary>
public class MediaFileInfo
{
    /// <summary>SHA1 hash of the file.</summary>
    public string Sha1 { get; set; } = string.Empty;

    /// <summary>Server file date (UTC ISO 8601), if available.</summary>
    public DateTime? Date { get; set; }

    /// <summary>Media type entity code (e.g. video, snap, icon).</summary>
    public string Entity { get; set; } = string.Empty;

    /// <summary>Romset name (e.g. atetris).</summary>
    public string Romset { get; set; } = string.Empty;

    /// <summary>File extension without dot (e.g. mp4, avi, png).</summary>
    public string Extension { get; set; } = string.Empty;
}

public class FilesApiResult
{
    /// <summary>Maps each media type to its file information.</summary>
    public Dictionary<MameMachineEntityType, MediaFileInfo> MediaTypes { get; set; } = [];
}
