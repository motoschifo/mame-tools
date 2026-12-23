#nullable enable
using System;
using Newtonsoft.Json;
namespace ArcadeDatabaseSdk.Net48.Services.Emulators;

public partial class SystemsApiResult
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("release")]
    public string? Release { get; set; }

    [JsonProperty("sequence")]
    public float Sequence { get; set; }

    [JsonProperty("date")]
    public DateTime ReleaseDate { get; set; }

    [JsonProperty("items")]
    public int Items { get; set; }
}
