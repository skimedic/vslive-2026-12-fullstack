// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - CarsController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/27
// ==================================

namespace AutoLot.Api.Controllers.AutoLot;

public class CarsController(IAppLogger appLogger, ICarRepo carRepo, IMakeRepo makeRepo) : CarCrudController(appLogger, carRepo, makeRepo)
{
    [HttpGet("bymake/{makeId?}")]
    public ActionResult<List<Car>> ByMake(int? makeId) => Ok(makeId is > 0 ? carRepo.GetAllByAsList(makeId.Value) : MainRepoInstance.GetAllAsList());
}