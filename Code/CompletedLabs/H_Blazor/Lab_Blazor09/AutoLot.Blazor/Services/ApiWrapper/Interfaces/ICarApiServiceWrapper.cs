// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - ICarApiServiceWrapper.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services.ApiWrapper.Interfaces;

public interface ICarApiServiceWrapper : IApiServiceWrapperBase<Car>
{
    Task<IEnumerable<Car>> GetCarsByMakeAsync(int id);
}