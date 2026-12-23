#nullable enable
using System.Threading.Tasks;
using ArcadeDatabaseSdk.Net48.Test.Tests;

namespace ArcadeDatabaseSdk.Net48.Test;

internal class Program
{
    static void Main(string[] args)
    {
        RunAsync().GetAwaiter().GetResult();
    }

    static async Task RunAsync()
    {
        //await ClassificationsTests.RunAsync();
        //await MameMachineTests.RunAsync();
        await SystemsTests.RunAsync();
    }
}
