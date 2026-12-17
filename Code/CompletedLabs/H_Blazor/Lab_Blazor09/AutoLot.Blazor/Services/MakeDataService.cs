// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - MakeDataService.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services;

public class MakeDataService(InMemoryDataStore store) : IMakeDataService
{
    public Task<Make> GetEntityAsync(int id)
    {
        var make = store.Makes.FirstOrDefault(m => m.Id == id);
        return Task.FromResult(make is null
            ? null
            : new Make
            {
                Id = make.Id,
                Name = make.Name,
                TimeStamp = make.TimeStamp,
                Cars = make.Cars.ToList()
            });
    }

    public Task<IEnumerable<Make>> GetAllEntitiesAsync() => Task.FromResult(store.Makes.AsEnumerable());

    public Task<Make> AddEntityAsync(Make entity)
    {
        entity.Id = store.Makes.Select(m => m.Id).DefaultIfEmpty().Max() + 1;
        store.Makes.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<Make> UpdateEntityAsync(Make entity)
    {
        var make = store.Makes.FirstOrDefault(m => m.Id == entity.Id);
        if (make != null)
        {
            make.Name = entity.Name;
        }

        return Task.FromResult(make);
    }

    public Task DeleteEntityAsync(Make entity)
    {
        var make = store.Makes.FirstOrDefault(m => m.Id == entity.Id);
        if (make is null)
        {
            return Task.CompletedTask;
        }

        if (store.Cars.Any(c => c.MakeId == make.Id))
        {
            throw new InvalidOperationException("Cannot delete a make while cars reference it.");
        }

        store.Makes.Remove(make);
        return Task.CompletedTask;
    }
}