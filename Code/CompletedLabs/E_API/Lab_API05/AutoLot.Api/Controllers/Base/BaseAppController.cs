// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - BaseAppController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, "application/problem+json")]
public class BaseAppController(IAppLogger appLogger) : ControllerBase
{
    protected readonly IAppLogger AppLoggerInstance = appLogger;
}
