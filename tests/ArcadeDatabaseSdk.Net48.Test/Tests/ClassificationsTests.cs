#nullable enable
using System;
using System.Linq;
using System.Threading.Tasks;
using ArcadeDatabaseSdk.Net48.Services;
using static ArcadeDatabaseSdk.Net48.Common.ApiResponse;
using static ArcadeDatabaseSdk.Net48.Services.Categories.ClassificationsApiResult;

namespace ArcadeDatabaseSdk.Net48.Test.Tests;

internal static class ClassificationsTests
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Classifications ===");

        var adbGenres = await ClassificationsService.Get(
            classificationType: ClassificationType.Genre,
            language: LanguageKind.en);

        Console.WriteLine($"Found {adbGenres.Data.Count} genres");

        foreach (var genre in adbGenres.Data.OrderBy(x => x.Description))
            Console.WriteLine($"- {genre.Description}");

        var currentLanguage = GetCurrentLanguage();

        if (currentLanguage != LanguageKind.en)
        {
            adbGenres = await ClassificationsService.Get(
                classificationType: ClassificationType.Genre,
                language: currentLanguage);

            Console.WriteLine();
            Console.WriteLine($"Translated to {currentLanguage}");

            foreach (var genre in adbGenres.Data.OrderBy(x => x.Description))
                Console.WriteLine($"- {genre.Description}");
        }
    }
}