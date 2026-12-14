// Copyright Information
// ==================================
// AutoLot - AutoLot.Dal.Tests - RepositoryFindTests.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

using AutoLot.Dal.Repos.Interfaces.Base;
using AutoLot.Models.Entities.Base;

namespace AutoLot.Dal.Tests.IntegrationTests;

[Collection("Integration Tests")]
public class RepositoryFindTests(ITestOutputHelper outputHelper)
    : BaseTest(outputHelper), IClassFixture<EnsureAutoLotDatabaseTestFixture>
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void ShouldApplyQueryFiltersEvenWhenEntitiesAreTracked(bool isDrivable, bool isNew)
    {
        ExecuteInATransaction(() =>
        {
            Context.Cars.Where(c => c.Id == 1).ExecuteUpdate(s =>
                s.SetProperty(c => c.IsDrivable, isDrivable)
                    .SetProperty(c => c.DateBuilt, new DateTime(isNew ? 2024 : 2019, 1, 1)));
            ICarRepo carRepo = new CarRepo(Context);
            ICarDriverRepo carDriverRepo = new CarDriverRepo(Context);
            Assert.NotNull(carRepo.FindIgnoreQueryFilters(1));
            Assert.NotNull(carDriverRepo.FindIgnoreQueryFilters(1));

            var expectedFound = isDrivable && isNew;
            Assert.Equal(expectedFound, carRepo.Find(1) != null);
            Assert.Equal(expectedFound, carRepo.FindAsNoTracking(1) != null);
            Assert.Equal(expectedFound, carDriverRepo.Find(1) != null);
            Assert.Equal(expectedFound, carDriverRepo.FindAsNoTracking(1) != null);
        });
    }

    [Fact]
    public void ShouldApplyBaseRepositoryQueryFiltersEvenWhenEntityIsTracked()
    {
        IRadioRepo repo = new RadioRepo(Context);
        Assert.NotNull(repo.FindIgnoreQueryFilters(10));

        Assert.Null(repo.Find(10));
        Assert.Null(repo.FindAsNoTracking(10));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ShouldUseRequestedFiltersAndTrackingAndPreserveIncludes(bool ignoreQueryFilters, bool noTracking)
    {
        ExecuteInATransaction(() =>
        {
            Context.Cars.Where(c => c.Id == 1).ExecuteUpdate(s =>
                s.SetProperty(c => c.IsDrivable, !ignoreQueryFilters).SetProperty(c => c.DateBuilt,
                    new DateTime(ignoreQueryFilters ? 2019 : 2024, 1, 1)));

            var car = VerifyFind(new CarRepo(Context), ignoreQueryFilters, noTracking);
            Assert.Equal(1, car.MakeNavigation.Id);
            Assert.Equal("VW", car.MakeNavigation.Name);

            var carDriver = VerifyFind(new CarDriverRepo(Context), ignoreQueryFilters, noTracking);
            Assert.Equal(1, carDriver.CarNavigation.Id);
            Assert.Equal(1, carDriver.DriverNavigation.Id);
            Assert.Equal("Fred", carDriver.DriverNavigation.PersonInformation.FirstName);

            VerifyFind(new RadioRepo(Context), ignoreQueryFilters, noTracking);
        });
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ShouldReturnNullForMissingIdentifiers(bool ignoreQueryFilters, bool noTracking)
    {
        Assert.Null(FindEntity(new CarRepo(Context), int.MaxValue, ignoreQueryFilters, noTracking));
        Assert.Null(FindEntity(new CarDriverRepo(Context), int.MaxValue, ignoreQueryFilters, noTracking));
        Assert.Null(FindEntity(new RadioRepo(Context), int.MaxValue, ignoreQueryFilters, noTracking));
        Assert.Empty(Context.ChangeTracker.Entries());
    }

    [Fact]
    public void ShouldReturnNullForNullIdentifiers()
    {
        Assert.Null(new CarRepo(Context).Find(null));
        Assert.Null(new CarDriverRepo(Context).Find(null));
        Assert.Null(new RadioRepo(Context).Find(null));
        Assert.Empty(Context.ChangeTracker.Entries());
    }

    public T VerifyFind<T>(IBaseRepo<T> repo, bool ignoreQueryFilters, bool noTracking) where T : BaseEntity, new()
    {
        Context.ChangeTracker.Clear();
        var entity = FindEntity(repo, 1, ignoreQueryFilters, noTracking);
        Assert.NotNull(entity);
        Assert.Equal(1, entity.Id);
        Assert.Equal(noTracking ? EntityState.Detached : EntityState.Unchanged, Context.Entry(entity).State);
        if (noTracking)
        {
            Assert.Empty(Context.ChangeTracker.Entries());
        }
        else
        {
            Assert.All(Context.ChangeTracker.Entries(), entry => Assert.Equal(EntityState.Unchanged, entry.State));
        }

        return entity;
    }

    public T FindEntity<T>(IBaseRepo<T> repo, int id, bool ignoreQueryFilters, bool noTracking)
        where T : BaseEntity, new() =>
        (ignoreQueryFilters, noTracking) switch
        {
            (false, false) => repo.Find(id),
            (false, true) => repo.FindAsNoTracking(id),
            (true, false) => repo.FindIgnoreQueryFilters(id),
            (true, true) => repo.FindIgnoreQueryFiltersAsNoTracking(id)
        };
}