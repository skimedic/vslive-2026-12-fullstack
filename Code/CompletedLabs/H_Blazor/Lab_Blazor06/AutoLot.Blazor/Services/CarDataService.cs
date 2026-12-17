// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - CarDataService.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services;

public class CarDataService(InMemoryDataStore store) : ICarDataService
{
    public Task<Car> GetEntityAsync(int id)
    {
        var car = store.Cars.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(car is null
            ? null
            : new Car
            {
                Id = car.Id,
                TimeStamp = car.TimeStamp,
                MakeId = car.MakeId,
                MakeNavigation = car.MakeNavigation,
                Color = car.Color,
                PetName = car.PetName,
                Price = car.Price,
                IsDrivable = car.IsDrivable,
                DateBuilt = car.DateBuilt,
                Display = car.Display
            });
    }

    public Task<IEnumerable<Car>> GetAllEntitiesAsync() => Task.FromResult(store.Cars.AsEnumerable());

    public Task<Car> AddEntityAsync(Car entity)
    {
        var make = store.Makes.FirstOrDefault(m => m.Id == entity.MakeId);
        if (make is null)
        {
            return Task.FromException<Car>(new MakeValidationException());
        }

        entity.Id = store.Cars.Select(c => c.Id).DefaultIfEmpty().Max() + 1;
        entity.MakeNavigation = make;
        store.Cars.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Car> UpdateEntityAsync(Car entity)
    {
        var car = store.Cars.FirstOrDefault(c => c.Id == entity.Id);
        if (car != null)
        {
            var make = store.Makes.FirstOrDefault(m => m.Id == entity.MakeId);
            if (make is null)
            {
                return Task.FromException<Car>(new MakeValidationException());
            }

            car.MakeId = entity.MakeId;
            car.Color = entity.Color;
            car.PetName = entity.PetName;
            car.Price = entity.Price;
            car.IsDrivable = entity.IsDrivable;
            car.DateBuilt = entity.DateBuilt;
            car.MakeNavigation = make;
        }

        return Task.FromResult(car);
    }

    public Task DeleteEntityAsync(Car entity)
    {
        var car = store.Cars.FirstOrDefault(c => c.Id == entity.Id);
        if (car is not null)
        {
            store.Cars.Remove(car);
        }

        return Task.CompletedTask;
    }

    public Task<IEnumerable<Car>> GetByMakeAsync(int makeId) => Task.FromResult(store.Cars.Where(c => c.MakeId == makeId).AsEnumerable());
}