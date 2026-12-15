// Copyright Information
// ==================================
// AutoLot - AutoLot.Services - CarDalDataService.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/27
// ==================================

namespace AutoLot.Services.DataServices.Dal;

public class CarDalDataService(IAppLogger appLogger, ICarRepo carRepo)
    : DalDataServiceBase<Car>(appLogger, carRepo), ICarDataService
{
    public Task<List<Car>> GetAllByMakeIdAsync(int? makeId) => Task.FromResult(makeId.HasValue
        ? carRepo.GetAllByAsList(makeId.Value)
        : carRepo.GetAllIgnoreQueryFiltersAsList());
}
