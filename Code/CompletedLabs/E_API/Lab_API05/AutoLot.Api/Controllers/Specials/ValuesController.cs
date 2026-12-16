// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - ValuesController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Specials;

[ApiVersionNeutral]
public class ValuesController(IAppLogger appLogger) : BaseAppController(appLogger)
{
    [HttpGet("problem")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [EndpointSummary("Return a not-found problem")]
    [EndpointDescription("Returns a not-found response to demonstrate problem handling. Example: GET /api/values/problem.")]
    public IActionResult Problem() => NotFound();

    [HttpGet("logging")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Write a test error log")]
    [EndpointDescription("Writes a test error message to the application log and returns an empty success response. Example: GET /api/values/logging.")]
    public IActionResult TestLogging()
    {
        AppLoggerInstance.LogAppError("Test error");
        return Ok();
    }

    [HttpGet("error")]
    [EndpointSummary("Demonstrate exception handling")]
    [EndpointDescription("Throws a test exception to demonstrate the API's error-handling response. Example: GET /api/values/error.")]
    public IActionResult TestExceptionHandling() => throw new Exception("Test Exception");
    [ApiExplorerSettings(IgnoreApi = true)]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [HttpGet("hidden/{id?}")]
    public ActionResult<string> HiddenEndPoint(
        int? id,
        ApiVersion apiVersion) =>
        $"Controller = {GetType().Name}{Environment.NewLine}Version = {apiVersion}";
}