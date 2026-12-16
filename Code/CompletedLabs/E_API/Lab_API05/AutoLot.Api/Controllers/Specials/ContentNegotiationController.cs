// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - ContentNegotiationController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Specials;

[ApiVersionNeutral]
public class ContentNegotiationController(IAppLogger appLogger) : BaseAppController(appLogger)
{
    [HttpGet]
    [Produces("application/json", "application/xml", "text/csv")]
    [ProducesResponseType<List<Driver>>(StatusCodes.Status200OK)]
    [EndpointSummary("List drivers in a negotiated format")]
    [EndpointDescription("Returns all drivers using JSON, XML, or CSV according to the request's accepted media types. Example: GET /api/contentnegotiation with Accept: application/json.")]
    public ActionResult<List<Driver>> Get([Description("Provides the driver repository used to retrieve the driver list."), FromServices] IDriverRepo driverRepo) => Ok(driverRepo.GetAllAsList());
}