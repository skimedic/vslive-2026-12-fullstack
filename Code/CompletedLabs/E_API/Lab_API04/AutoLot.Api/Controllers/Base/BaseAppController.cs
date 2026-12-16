// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - BaseAppController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
public class BaseAppController(IAppLogger appLogger) : ControllerBase
{
    protected readonly IAppLogger AppLoggerInstance = appLogger;
}
