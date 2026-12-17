// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - Program.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

using AutoLot.Blazor;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddTransient<OutputLog>();
builder.Services.AddScoped<InMemoryDataStore>();
builder.Services.AddScoped<ICarDataService, CarDataService>();
builder.Services.AddScoped<IMakeDataService, MakeDataService>();
builder.Services.Configure<DealerInfo>(builder.Configuration.GetSection(nameof(DealerInfo)));

builder.Services.AddCascadingValue("LeastFavoriteColor", sp => "Purple");

builder.Services.AddModelValidation();

builder.Services.AddKeyedScoped(typeof(IBrowserStorageService<>), nameof(LocalStorageService<>), typeof(LocalStorageService<>));
builder.Services.AddKeyedScoped(typeof(IBrowserStorageService<>), nameof(SessionStorageService<>), typeof(SessionStorageService<>));

builder.Services.AddScoped(sp => new HttpClient
    {
        BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
    });

await builder.Build().RunAsync();