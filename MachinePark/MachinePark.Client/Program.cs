using MachinePark.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace MachinePark.Client;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.Services.AddScoped<MachineService>();

        await builder.Build().RunAsync();
    }
}