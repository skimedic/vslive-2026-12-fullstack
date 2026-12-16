// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - ValuesController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/27
// ==================================

namespace AutoLot.Api.Controllers.Specials;


public class ValuesController(IAppLogger appLogger) : BaseAppController(appLogger)
{
    [HttpGet("problem")]
    public IActionResult Problem() => NotFound();

    [HttpGet("logging")]
    public IActionResult TestLogging()
    {
        AppLoggerInstance.LogAppError("Test error");
        return Ok();
    }

    [HttpGet("error")]
    public IActionResult TestExceptionHandling() => throw new Exception("Test Exception");
}
