// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - CarsBetaController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.AutoLot;

[ApiVersion("2.5-Beta")]
[ApiVersion(3.0, "Beta")]
public class CarsBetaController(IAppLogger appLogger, ICarRepo carRepo, IMakeRepo makeRepo) : CarCrudController(appLogger, carRepo, makeRepo)
{
    [MapToApiVersion("2.5-Beta")]
    [HttpGet]
    [ProducesResponseType<List<Car>>(StatusCodes.Status200OK)]
    [EndpointSummary("List cars in API version 2.5 Beta")]
    [EndpointDescription("Returns the car inventory for API version 2.5 Beta. Example: GET /api/v2.5-Beta/cars.")]
    public ActionResult<List<Car>> GetAllFuture() => throw new NotImplementedException("I'm working on it");

    [MapToApiVersion("3.0-Beta")]
    [HttpGet]
    [ProducesResponseType<List<Car>>(StatusCodes.Status200OK)]
    [EndpointSummary("List cars in API version 3.0 Beta")]
    [EndpointDescription("Returns the car inventory for API version 3.0 Beta. Example: GET /api/v3.0-Beta/cars.")]
    public ActionResult<List<Car>> GetAllFutureBeta() => throw new NotImplementedException("I'm working on it");
}