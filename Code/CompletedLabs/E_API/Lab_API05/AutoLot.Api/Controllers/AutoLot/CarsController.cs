// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - CarsController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.AutoLot;

[ApiVersion(1.0)]
public class CarsController(IAppLogger appLogger, ICarRepo carRepo, IMakeRepo makeRepo) : CarCrudController(appLogger, carRepo, makeRepo)
{
    [HttpGet("bymake/{makeId?}")]
    [ProducesResponseType<List<Car>>(StatusCodes.Status200OK)]
    [EndpointSummary("List cars by make")]
    [EndpointDescription("Returns cars for the specified make, or all cars when the make identifier is omitted. Example: GET /api/cars/bymake/1.")]
    public ActionResult<List<Car>> ByMake([Description("Optional make identifier used to filter the cars.")] int? makeId) => Ok(makeId is > 0 ? carRepo.GetAllByAsList(makeId.Value) : MainRepoInstance.GetAllAsList());

    [ApiVersion(1.5, Deprecated = true)]
    [HttpGet]
    [ProducesResponseType<List<Car>>(StatusCodes.Status200OK)]
    [EndpointSummary("Get cars from the deprecated endpoint")]
    [EndpointDescription("This deprecated endpoint demonstrates the configured error handling and always throws an exception. Example: GET /api/cars.")]
    public ActionResult<List<Car>> GetAllBad() => throw new Exception("I said not to use this one");
}