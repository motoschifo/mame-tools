#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using ArcadeDatabaseSdk.Net48.Services;

namespace ArcadeDatabaseSdk.Net48.Test.Tests;

internal static class MameMachineTests
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Mame Machine Tetris ===");
        var catalog = await MameMachinesService.GetFilesCatalogAsync("atetris");
        Console.WriteLine($"Found {catalog.MediaTypes.Count} media types");
        foreach (var media in catalog.MediaTypes.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{media.Key}: {media.Value}");
        }

        Console.WriteLine("=== Mame Machine Metal slug ===");
        catalog = await MameMachinesService.GetFilesCatalogAsync("mslug");
        Console.WriteLine($"Found {catalog.MediaTypes.Count} media types");
        foreach (var media in catalog.MediaTypes.OrderBy(x => x.Key))
        {
            Console.WriteLine($"{media.Key}: {media.Value}");
        }
    }
}