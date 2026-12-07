using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Wasl.Application;
using Wasl.Client.Core;
using Wasl.UI;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services
    .AddWaslApplication()
    .AddWaslClientCore()
    .AddWaslUi();

await builder.Build().RunAsync();
