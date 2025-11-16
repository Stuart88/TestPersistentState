using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TestPersistentState.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddSingleton<IMyService, MyService>();

await builder.Build().RunAsync();
