// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - HealthCheckController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers;

[ApiVersionNeutral]
public class HealthCheckController(IAppLogger appLogger) : BaseAppController(appLogger)
{
    [HttpOptions]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [EndpointSummary("Report supported API versions")]
    [EndpointDescription("Returns the current API version and publishes supported and deprecated versions in response headers. Example: OPTIONS /api/healthcheck.")]
    public ActionResult<string> Options([Description("Provides the API version descriptions used to populate the response headers."), FromServices] IApiVersionDescriptionProvider provider)
    {
        Response.Headers["Allow"] = "GET, POST, PUT, DELETE, OPTIONS";
        var supportedVersions = provider.ApiVersionDescriptions.Where(d => !d.IsDeprecated).Select(d => d.ApiVersion.ToString()).Distinct().OrderBy(v => v).ToArray();
        var deprecatedVersions = provider.ApiVersionDescriptions.Where(d => d.IsDeprecated).Select(d => d.ApiVersion.ToString()).Distinct().OrderBy(v => v).ToArray();
        Response.Headers["api-supported-versions"] = string.Join(", ", supportedVersions);
        if (deprecatedVersions.Length > 0)
        {
            Response.Headers["api-deprecated-versions"] = string.Join(", ", deprecatedVersions);
        }

        var requestedVersion = HttpContext.RequestedApiVersion?.ToString() ?? "0.0";
        return Ok($"Worked: {requestedVersion}");
    }
}