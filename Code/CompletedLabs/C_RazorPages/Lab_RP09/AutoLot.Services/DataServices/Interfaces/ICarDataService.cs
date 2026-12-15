// Copyright Information
// ==================================
// AutoLot - AutoLot.Services - ICarDataService.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Services.DataServices.Interfaces;

public interface ICarDataService : IDataServiceBase<Car>
{
    Task<List<Car>> GetAllByMakeIdAsync(int? makeId);
}