// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - Program.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.ConfigureSerilog(builder.Configuration);
builder.Services.RegisterLoggingInterfaces();


var mvcBuilder = builder.Services.AddControllers(options =>
    {
        options.Filters.Add(new CustomExceptionFilterAttribute(builder.Environment));
        options.RespectBrowserAcceptHeader = true;
        options.OutputFormatters.Add(new CustomCsvOutputFormatter());
    })
    //This is for controllers, not used by minimal APIs
    .AddJsonOptions(options =>
    {
    	options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.PascalCase;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    }).ConfigureApiBehaviorOptions(options =>
    {
        //suppress automatic model state binding errors
        options.SuppressModelStateInvalidFilter = true;
        //suppress all binding inference
        //options.SuppressInferBindingSourcesForParameters= true;
        //suppress multipart/form-data content type inference
        //options.SuppressConsumesConstraintForFormFileParameters = true;
        //Don't create a problem details error object if set to true
        options.SuppressMapClientErrors = false;
        options.ClientErrorMapping[StatusCodes.Status404NotFound].Link = "https://httpstatuses.com/404";
        options.ClientErrorMapping[StatusCodes.Status404NotFound].Title = "Invalid location";
    }).AddXmlSerializerFormatters();

if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Local"))
{
    mvcBuilder.AddDependencyChecking(builder.Host, true);
}

var connectionString = builder.Configuration.GetConnectionString("AutoLot");
builder.Services.AddAutoLotDal(connectionString);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", pb =>
    {
        pb.AllowAnyHeader().AllowAnyMethod()
            //.AllowCredentials()
            .AllowAnyOrigin();
    });
});

builder.Services.AddScoped(typeof(IDataShaper<>), typeof(DataShaper<>));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //Initialize the database
    if (app.Configuration.GetValue<bool>("RebuildDataBase"))
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        SampleDataInitializer.ClearAndReseedDatabase(dbContext);
    }
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();