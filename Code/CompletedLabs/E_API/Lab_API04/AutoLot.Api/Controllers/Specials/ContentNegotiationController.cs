// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - ContentNegotiationController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Specials;

public class ContentNegotiationController(IAppLogger appLogger) : BaseAppController(appLogger)
{
    [HttpGet]
    [Produces("application/json", "application/xml", "text/csv")]
    public ActionResult<List<Driver>> Get([FromServices] IDriverRepo driverRepo) => Ok(driverRepo.GetAllAsList());
}