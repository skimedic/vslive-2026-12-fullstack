// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - Version1Controller.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Versions;

[ApiVersion(1.0)]
public class Version1Controller(IAppLogger appLogger) : VersionControllerBase(appLogger)
{
    [HttpGet]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [EndpointSummary("Get version information")]
    [EndpointDescription("Returns the controller name and requested API version. Example: GET /api/v1/version?api-version=1.0.")]
    public virtual ActionResult<string> Get([Description("The API version requested by the client.")] ApiVersion apiVersion) => $"Controller = {GetType().Name}{Environment.NewLine}Version = {apiVersion}";

    [HttpGet("{id}")]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [EndpointSummary("Get version information for an identifier")]
    [EndpointDescription("Returns the controller name, requested API version, and supplied identifier. Example: GET /api/v1/version/1?api-version=1.0.")]
    public virtual ActionResult<string> Get([Description("The identifier to include in the version response.")] int id)
    {
        ApiVersion version = HttpContext.RequestedApiVersion;
        var newLine = Environment.NewLine;
        return $"Controller = {GetType().Name}{newLine}Version = {version}{newLine}id = {id}";
    }
}