using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DocuTrack;
using DocuTrack.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<LocalStore>();
builder.Services.AddSingleton<AuthState>();

var host = builder.Build();
var store = host.Services.GetRequiredService<LocalStore>();
await store.InitializeSeedAsync();

await host.RunAsync();
