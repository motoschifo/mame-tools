#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using ArcadeDatabaseSdk.Net48.Services;
using static ArcadeDatabaseSdk.Net48.Services.Emulators.SystemsApiResult;

namespace ArcadeDatabaseSdk.Net48.Test.Tests;

internal static class SystemsTests
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Mame systems ===");
        var result = await SystemsService.Get(SystemType.Mame);
        Console.WriteLine($"Found {result.Data.Count} items");
        foreach (var item in result.Data.OrderBy(x => x.Sequence))
        {
            Console.WriteLine($"{item.Id}: {item.Name} {item.Release} ({item.ReleaseDate:MM/dd/yyyy})");
        }

        Console.WriteLine("=== Mess systems ===");
        result = await SystemsService.Get(SystemType.Mess);
        Console.WriteLine($"Found {result.Data.Count} items");
        foreach (var item in result.Data.OrderBy(x => x.Sequence))
        {
            Console.WriteLine($"{item.Id}: {item.Name} {item.Release} ({item.ReleaseDate:MM/dd/yyyy})");
        }
    }
}