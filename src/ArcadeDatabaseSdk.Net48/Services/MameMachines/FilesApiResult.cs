#nullable enable
using System.Collections.Generic;
using ArcadeDatabaseSdk.Net48.Common;

namespace ArcadeDatabaseSdk.Net48.Services.MameMachines;

public class FilesApiResult
{
    public Dictionary<MameMachineEntityType, string> MediaTypes { get; set; } = [];
}
