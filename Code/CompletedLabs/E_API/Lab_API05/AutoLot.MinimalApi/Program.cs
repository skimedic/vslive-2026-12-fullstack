// Copyright Information
// ==================================
// AutoLot - AutoLot.MinimalApi - Program.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

var builder = WebApplication.CreateBuilder(args);
var defaultVersion = ApiVersion.Default;
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = defaultVersion;
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    // NOTE: In a real application, pick one method, not all of them
    options.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader(), new QueryStringApiVersionReader(), //defaults to "api-version"
        new QueryStringApiVersionReader("v"), new HeaderApiVersionReader("x-ms-api-version"), new HeaderApiVersionReader("x-ms-v"), new MediaTypeApiVersionReader(), //defaults to "v"
        new MediaTypeApiVersionReader("api-version"));
    options.ApiVersionSelector = new DefaultApiVersionSelector(options);
    options.RouteConstraintName = "apiVersion";
    options.UnsupportedApiVersionStatusCode = StatusCodes.Status400BadRequest;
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
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.SerializerOptions.WriteIndented = true;
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

var usersApi = app.NewVersionedApi("Users");
var usersv1 = usersApi.MapGroup("api/users").HasDeprecatedApiVersion(1, 0);
var usersv2 = usersApi.MapGroup("api/users").HasApiVersion(new ApiVersion(2, 0));
usersv1.MapGet("", () => TypedResults.Ok(new[] { new UserV1(1, "John Doe"), new UserV1(2, "Alice Dewett"), }));
usersv2.MapGet("", () => TypedResults.Ok(new[] { new UserV2(1, "John Doe", new DateOnly(1990, 1, 1)), new UserV2(2, "Alice Dewett", new DateOnly(1992, 2, 2)), }));
usersApi.MapGet("api/health", (HttpContext context) =>
{
    ApiVersion? version = context.RequestedApiVersion;
    return TypedResults.Ok(new { Status = "Healthy", RequestedVersion = version?.ToString() ?? "Not specified" });
}).IsApiVersionNeutral();

ApiVersionSet versionSet = app.NewApiVersionSet().HasDeprecatedApiVersion(new ApiVersion(1, 0)).HasApiVersion(new ApiVersion(2, 0)).ReportApiVersions().Build();
var clientsv1 = app.MapGroup("api").WithApiVersionSet(versionSet);
clientsv1.MapGet("/client1", () => TypedResults.Ok(new[] { new UserV1(1, "John Doe"), new UserV1(2, "Alice Dewett"), })).MapToApiVersion(1.0);

clientsv1.MapGet("/client2", () => TypedResults.Ok(new[] { new UserV2(1, "John Doe", new DateOnly(1990, 1, 1)), new UserV2(2, "Alice Dewett", new DateOnly(1992, 2, 2)), })).MapToApiVersion(2.0);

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
            var name = $"Minimal API Version {description.ApiVersion.ToString()}{isDeprecated}";
            options.AddDocument(description.GroupName, name, isDefault: i == descriptions.Count - 1);
        }
    });
}

app.UseHttpsRedirection();

app.Run();

record UserV1(int Id, string Name);

record UserV2(int Id, string Name, DateOnly BirthDate);