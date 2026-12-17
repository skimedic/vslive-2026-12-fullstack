// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - CarApiDataService.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services;

public class CarApiDataService(ICarApiServiceWrapper serviceWrapper) : ICarDataService
{
    internal Car CreateCleanCar(Car entity) =>
        new()
        {
            Id = entity.Id,
            Color = entity.Color,
            DateBuilt = entity.DateBuilt,
            IsDrivable = entity.IsDrivable,
            MakeId = entity.MakeId,
            PetName = entity.PetName,
            Price = entity.Price,
            TimeStamp = entity.TimeStamp
        };

    public async Task<Car> GetEntityAsync(int id) => await serviceWrapper.GetEntityAsync(id).ConfigureAwait(false);
    public async Task<IEnumerable<Car>> GetAllEntitiesAsync() => await serviceWrapper.GetAllEntitiesAsync().ConfigureAwait(false);

    public async Task<Car> AddEntityAsync(Car entity)
    {
        try
        {
            return await serviceWrapper.AddEntityAsync(CreateCleanCar(entity)).ConfigureAwait(false);
        }
        catch (ApiValidationException ex) when (HasMakeError(ex))
        {
            throw new MakeValidationException(ex);
        }
    }

    public async Task<Car> UpdateEntityAsync(Car entity)
    {
        try
        {
            return await serviceWrapper.UpdateEntityAsync(CreateCleanCar(entity)).ConfigureAwait(false);
        }
        catch (ApiValidationException ex) when (HasMakeError(ex))
        {
            throw new MakeValidationException(ex);
        }
    }

    private static bool HasMakeError(ApiValidationException exception) => exception.Errors.Keys.Any(key => string.Equals(key, nameof(Car.MakeId), StringComparison.OrdinalIgnoreCase));
    public async Task DeleteEntityAsync(Car entity) => await serviceWrapper.DeleteEntityAsync(CreateCleanCar(entity)).ConfigureAwait(false);
    public async Task<IEnumerable<Car>> GetByMakeAsync(int makeId) => await serviceWrapper.GetCarsByMakeAsync(makeId).ConfigureAwait(false);
}