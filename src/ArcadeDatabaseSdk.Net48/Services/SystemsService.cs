#nullable enable
using System.Threading.Tasks;
using ArcadeDatabaseSdk.Net48.Common;
using ArcadeDatabaseSdk.Net48.Services.Emulators;
using static ArcadeDatabaseSdk.Net48.Services.Emulators.SystemsApiResult;

namespace ArcadeDatabaseSdk.Net48.Services;

public static class SystemsService
{
    public static async Task<ApiResponse<SystemsApiResult>> Get(SystemType systemType)
    {
        return await HttpClientReader.GetSystemsService<SystemsApiResult>(systemType.ToString().ToLower());
    }
}
