// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - Version2Controller.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Versions;

[ApiVersion(2.0)]
public class Version2Controller(IAppLogger appLogger) : Version1Controller(appLogger)
{
    [HttpGet]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [EndpointSummary("Get version 2 information")]
    [EndpointDescription("Returns the controller name and requested API version for API version 2. Example: GET /api/v2/version?api-version=2.0.")]
    public override ActionResult<string> Get([Description("The API version requested by the client.")] ApiVersion apiVersion)
        => $"Controller = {GetType().Name}{Environment.NewLine}Version = {apiVersion}";

    [HttpGet("{id}")]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [EndpointSummary("Get version 2 information for an identifier")]
    [EndpointDescription("Returns the controller name, requested API version, and supplied identifier for API version 2. Example: GET /api/v2/version/1?api-version=2.0.")]
    public override ActionResult<string> Get([Description("The identifier to include in the version response.")] int id)
    {
        ApiVersion version = HttpContext.RequestedApiVersion;
        var newLine = Environment.NewLine;
        return $"Controller = {GetType().Name}{newLine}Version = {version}{newLine}id = {id}";
    }
}