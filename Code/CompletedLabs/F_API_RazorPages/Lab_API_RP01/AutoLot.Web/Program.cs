// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Program.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

var builder = WebApplication.CreateBuilder(args);
builder.ConfigureSerilog(builder.Configuration);
builder.Services.RegisterLoggingInterfaces();

if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.UseStaticWebAssets();
}


// Add services to the container.
var mvcBuilder = builder.Services.AddRazorPages();
if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Local"))
{
    mvcBuilder.AddDependencyChecking(builder.Host, false);
}

builder.Services.AddKeyedScoped<ISimpleService, SimpleServiceOne>(nameof(SimpleServiceOne));
builder.Services.AddKeyedScoped<ISimpleService, SimpleServiceTwo>(nameof(SimpleServiceTwo));
builder.Services.Configure<DealerInfo>(builder.Configuration.GetSection(nameof(DealerInfo)));
builder.Services.AddHttpContextAccessor();

//builder.Services.AddScoped<ICarDataService, CarDalDataService>();
//builder.Services.AddScoped<IMakeDataService, MakeDalDataService>();
//var connectionString = builder.Configuration.GetConnectionString("AutoLot");
//builder.Services.AddAutoLotDal(connectionString);
if (builder.Configuration.GetValue<bool>("UseApi"))
{
    builder.Services.ConfigureApiServiceWrapper(builder.Configuration);
    builder.Services.AddScoped<ICarDataService, CarApiDataService>();
    builder.Services.AddScoped<IMakeDataService, MakeApiDataService>();
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("AutoLot");
    builder.Services.AddAutoLotDal(connectionString);
    builder.Services.AddScoped<ICarDataService, CarDalDataService>();
    builder.Services.AddScoped<IMakeDataService, MakeDalDataService>();
}

if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Local"))
{
    builder.Services.AddWebOptimizer(false, false);
}
else
{
    builder.Services.AddAndConfigureWebOptimizer();
}
builder.Services.AddAndConfigureCookieOptions();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    if (!builder.Configuration.GetValue<bool>("UseApi") && app.Configuration.GetValue<bool>("RebuildDataBase"))
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SampleDataInitializer.ClearAndReseedDatabase(dbContext);
    }
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days.
    // You may want to change this for production scenarios; see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseCookiePolicy();
app.UseHttpsRedirection();
app.UseWebOptimizer();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
//app.MapStaticAssets();
app.MapRazorPages();
//app.MapRazorPages()
//   .WithStaticAssets();

app.Run();
