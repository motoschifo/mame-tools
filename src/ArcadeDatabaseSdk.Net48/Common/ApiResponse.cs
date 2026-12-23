#nullable enable
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace ArcadeDatabaseSdk.Net48.Common;

public class ApiResponse<T>
{
    [JsonProperty("version")]
    public int Version { get; set; } = 1;

    [JsonProperty("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [JsonProperty("data")]
    public List<T> Data { get; set; } = [];
}