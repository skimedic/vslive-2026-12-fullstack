// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - Program.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

using AutoLot.Blazor;
using Microsoft.AspNetCore.Components.Web;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddTransient<OutputLog>();
//builder.Services.AddScoped<InMemoryDataStore>();
//builder.Services.AddScoped<ICarDataService, CarDataService>();
//builder.Services.AddScoped<IMakeDataService, MakeDataService>();
//builder.Services.AddScoped(sp => new HttpClient
//{
//    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
//});
if (builder.Configuration.GetValue<bool>("UseApi"))
{
    if (builder.HostEnvironment.IsDevelopment())
    {
        builder.Services.AddOptions<ApiServiceSettings>().BindConfiguration(nameof(ApiServiceSettings)).ValidateDataAnnotations();
    }
    else
    {
        builder.Services.Configure<ApiServiceSettings>(builder.Configuration.GetSection(nameof(ApiServiceSettings)));
    }
    builder.Services.AddHttpClient<ICarApiServiceWrapper, CarApiServiceWrapper>();
    builder.Services.AddHttpClient<IMakeApiServiceWrapper, MakeApiServiceWrapper>();
    builder.Services.AddScoped<ICarDataService, CarApiDataService>();
    builder.Services.AddScoped<IMakeDataService, MakeApiDataService>();
}
else
{
    builder.Services.AddScoped<InMemoryDataStore>();
    builder.Services.AddScoped<ICarDataService, CarDataService>();
    builder.Services.AddScoped<IMakeDataService, MakeDataService>();
}

builder.Services.Configure<DealerInfo>(builder.Configuration.GetSection(nameof(DealerInfo)));

builder.Services.AddCascadingValue("LeastFavoriteColor", sp => "Purple");
builder.Services.AddModelValidation();
builder.Services.AddKeyedScoped(typeof(IBrowserStorageService<>), nameof(LocalStorageService<>), typeof(LocalStorageService<>));
builder.Services.AddKeyedScoped(typeof(IBrowserStorageService<>), nameof(SessionStorageService<>), typeof(SessionStorageService<>));

var host = builder.Build();
if (builder.Configuration.GetValue<bool>("UseApi"))
{
    try
    {
        // WebAssemblyHost does not run the generic host's startup validators.
        _ = host.Services.GetRequiredService<IOptions<ApiServiceSettings>>().Value;
    }
    catch (OptionsValidationException ex)
    {
        var diagnostic = builder.HostEnvironment.IsDevelopment()
            ? ex.ToString()
            : "The application could not start because its configuration is invalid.";
        try
        {
            await host.Services.GetRequiredService<IJSRuntime>().InvokeVoidAsync("skimedicInterop.showStartupError", diagnostic);
        }
        catch (JSException)
        {
            Console.Error.WriteLine(diagnostic);
            throw;
        }

        return;
    }
}

await host.RunAsync();