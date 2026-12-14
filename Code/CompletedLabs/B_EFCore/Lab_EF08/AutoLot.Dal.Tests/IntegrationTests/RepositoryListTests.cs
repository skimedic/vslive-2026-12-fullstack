// Copyright Information
// ==================================
// AutoLot - AutoLot.Dal.Tests - RepositoryListTests.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

namespace AutoLot.Dal.Tests.IntegrationTests;

[Collection("Integration Tests")]
public class RepositoryListTests(ITestOutputHelper outputHelper)
    : BaseTest(outputHelper), IClassFixture<EnsureAutoLotDatabaseTestFixture>
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ShouldReturnMatchingCarListsWithoutTracking(bool ignoreFilters)
    {
        ExecuteInATransaction(() =>
        {
            SetUpFilteredCars();
            ICarRepo repo = new CarRepo(Context);
            var tracked = ignoreFilters ? repo.GetAllIgnoreQueryFiltersAsList() : repo.GetAllAsList();
            var expectedIds = tracked.Select(car => car.Id).ToArray();
            Assert.NotEmpty(tracked);
            Assert.All(tracked, car => Assert.Equal(EntityState.Unchanged, Context.Entry(car).State));
            Context.ChangeTracker.Clear();

            var untracked = ignoreFilters
                ? repo.GetAllIgnoreQueryFiltersAsListAsNoTracking()
                : repo.GetAllAsListAsNoTracking();
            Assert.Equal(expectedIds, untracked.Select(car => car.Id));
            Assert.Contains(untracked, car => car.Id == 1);
            Assert.Equal(ignoreFilters, untracked.Any(car => car.Id == 2));
            Assert.Equal(ignoreFilters, untracked.Any(car => car.Id == 3));
            Assert.All(untracked, car => Assert.NotNull(car.MakeNavigation));
            Assert.Empty(Context.ChangeTracker.Entries());
        });
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ShouldIgnoreOnlySelectedFiltersWithoutTracking(bool ignoreDrivable, bool ignoreNew)
    {
        ExecuteInATransaction(() =>
        {
            SetUpFilteredCars();
            ICarRepo repo = new CarRepo(Context);
            List<string> filters = [];
            if (ignoreDrivable)
            {
                filters.Add(CarConfiguration.IsDriveableFilterName);
            }

            if (ignoreNew)
            {
                filters.Add(CarConfiguration.IsNewQueryFilterName);
            }

            var tracked = repo.GetAllIgnoreQueryFiltersAsList(filters);
            var expectedIds = tracked.Select(car => car.Id).ToArray();
            Assert.NotEmpty(tracked);
            Context.ChangeTracker.Clear();

            var untracked = repo.GetAllIgnoreQueryFiltersAsListAsNoTracking(filters);
            Assert.Equal(expectedIds, untracked.Select(car => car.Id));
            Assert.Contains(untracked, car => car.Id == 1);
            Assert.Equal(ignoreNew, untracked.Any(car => car.Id == 2));
            Assert.Equal(ignoreDrivable, untracked.Any(car => car.Id == 3));
            Assert.All(untracked, car => Assert.NotNull(car.MakeNavigation));
            Assert.Empty(Context.ChangeTracker.Entries());
        });
    }

    [Fact]
    public void ShouldReturnCarsByMakeWithoutTracking()
    {
        ICarRepo repo = new CarRepo(Context);
        var tracked = repo.GetAllByAsList(1);
        var expectedIds = tracked.Select(car => car.Id).ToArray();
        Assert.NotEmpty(tracked);
        Assert.All(tracked, car => Assert.Equal(EntityState.Unchanged, Context.Entry(car).State));
        Context.ChangeTracker.Clear();

        var untracked = repo.GetAllByAsListAsNoTracking(1);
        Assert.Equal(expectedIds, untracked.Select(car => car.Id));
        Assert.All(untracked, car =>
        {
            Assert.Equal(1, car.MakeId);
            Assert.Equal("VW", car.MakeNavigation.Name);
        });
        Assert.DoesNotContain(untracked, car => car.Id == 10);
        Assert.Empty(Context.ChangeTracker.Entries());
        Assert.Empty(repo.GetAllByAsListAsNoTracking(int.MaxValue));
    }

    [Fact]
    public void ShouldPreserveSpecializedIncludesAndBaseQueryFiltersWithoutTracking()
    {
        ICarDriverRepo carDriverRepo = new CarDriverRepo(Context);
        var trackedCarDrivers = carDriverRepo.GetAllAsList();
        var expectedIds = trackedCarDrivers.Select(carDriver => carDriver.Id).ToArray();
        Assert.NotEmpty(trackedCarDrivers);
        Context.ChangeTracker.Clear();

        var untrackedCarDrivers = carDriverRepo.GetAllAsListAsNoTracking();
        Assert.Equal(expectedIds, untrackedCarDrivers.Select(carDriver => carDriver.Id));
        Assert.All(untrackedCarDrivers, carDriver =>
        {
            Assert.NotNull(carDriver.CarNavigation);
            Assert.NotNull(carDriver.DriverNavigation);
        });
        Assert.Empty(Context.ChangeTracker.Entries());

        IRadioRepo radioRepo = new RadioRepo(Context);
        var radios = radioRepo.GetAllAsListAsNoTracking();
        Assert.NotEmpty(radios);
        Assert.DoesNotContain(radios, radio => radio.Id == 10);
        Assert.Contains(radioRepo.GetAllIgnoreQueryFiltersAsListAsNoTracking(), radio => radio.Id == 10);
        Assert.Empty(Context.ChangeTracker.Entries());
    }

    [Fact]
    public void ShouldNotReuseOrModifyAnAlreadyTrackedEntity()
    {
        ICarRepo repo = new CarRepo(Context);
        var tracked = repo.Find(1);
        Assert.NotNull(tracked);
        var count = Context.ChangeTracker.Entries().Count();

        var untracked = Assert.Single(repo.GetAllAsListAsNoTracking(), car => car.Id == 1);
        Assert.NotSame(tracked, untracked);
        Assert.Equal(EntityState.Unchanged, Context.Entry(tracked).State);
        Assert.Equal(EntityState.Detached, Context.Entry(untracked).State);
        Assert.Equal(count, Context.ChangeTracker.Entries().Count());
    }

    internal void SetUpFilteredCars()
    {
        Context.Cars.IgnoreQueryFilters().Where(car => car.Id <= 3).ExecuteUpdate(setters =>
            setters.SetProperty(car => car.IsDrivable, car => car.Id != 3).SetProperty(car => car.DateBuilt,
                car => car.Id == 2 ? new DateTime(2019, 1, 1) : new DateTime(2024, 1, 1)));
    }
}