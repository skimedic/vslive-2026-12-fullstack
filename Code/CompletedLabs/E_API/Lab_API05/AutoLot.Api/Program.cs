// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - Program.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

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

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.SerializerOptions.WriteIndented = true;
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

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

var defaultVersion = ApiVersion.Default;
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = defaultVersion;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader(), new QueryStringApiVersionReader(), //defaults to "api-version"
        new QueryStringApiVersionReader("v"), new HeaderApiVersionReader("x-ms-api-version"), new HeaderApiVersionReader("x-ms-v"), new MediaTypeApiVersionReader(), //defaults to "v"
        new MediaTypeApiVersionReader("api-version"));
    options.ApiVersionSelector = new DefaultApiVersionSelector(options);
    options.RouteConstraintName = "apiVersion";
    options.UnsupportedApiVersionStatusCode = StatusCodes.Status400BadRequest;
}).AddMvc().AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
    options.AddApiVersionParametersWhenVersionNeutral = true;
}).AddOpenApi(options =>
{
    options.Document.AddScalarTransformers();
    options.Document.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Contact = new OpenApiContact() { Email = "skimedic@gmail.com", Name = "Philip Japikse", Url = new Uri("https://www.skimedic.com") };
        document.Info.License = new OpenApiLicense() { Name = "MIT", Url = new Uri("https://opensource.org/licenses/MIT") };
        document.Info.Summary = "API Endpoints for the AutoLot application";
        document.Tags = new HashSet<OpenApiTag>
        {
            new OpenApiTag { Name = "Cars", Description = "Operations related to cars" }, new OpenApiTag { Name = "ScalarExamples", Description = "Operations related to Scalar UI" }
        };
        return Task.CompletedTask;
    });
});


builder.Services.AddProblemDetails();
builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<IApiControllerSpecification, ApiBehaviorSpecification>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();
    app.MapScalarApiReference(options =>
    {
        options.ForceLightMode();
        var descriptions = app.DescribeApiVersions();
        for (var i = 0; i < descriptions.Count; i++)
        {
            var description = descriptions[i];
            var isDeprecated = description.IsDeprecated ? " (Deprecated)" : "";
            var name = $"AutoLot API Version {description.ApiVersion.ToString()}{isDeprecated}";
            options.AddDocument(description.GroupName, name, isDefault: i == 0);
        }
    });
    app.UseSwaggerUI(options =>
    {
        foreach (var versionDescription in app.DescribeApiVersions())
        {
            var groupName = versionDescription.GroupName;
            var url = $"/openapi/{groupName}.json";
            var name = $"AutoLot API: {groupName}";
            options.SwaggerEndpoint(url, name);
        }
    });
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