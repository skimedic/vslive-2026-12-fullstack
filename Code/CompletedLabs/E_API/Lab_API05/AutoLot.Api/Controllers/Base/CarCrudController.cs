// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - CarCrudController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/16
// ==================================

namespace AutoLot.Api.Controllers.Base;

public abstract class CarCrudController(IAppLogger appLogger, ICarRepo carRepo, IMakeRepo makeRepo)
    : BaseCrudController<Car>(appLogger, carRepo)
{
    private const string MakeError = "The selected make is no longer available. Choose another make or reload the page.";

    protected override void ValidateEntity(Car entity)
    {
        if (makeRepo.FindAsNoTracking(entity.MakeId) is null)
        {
            ModelState.AddModelError(nameof(Car.MakeId), MakeError);
        }
    }

    protected override bool HandleWriteException(CustomDbUpdateException exception)
    {
        if (exception.InnerException is not DbUpdateException { InnerException: SqlException sqlException } ||
            !sqlException.Errors.Cast<SqlError>().Any(error => error.Number == 547 &&
                error.Message.Contains("\"FK_Inventory_Makes_MakeId\"", StringComparison.Ordinal)))
        {
            return false;
        }

        AppLoggerInstance.LogAppWarning("The selected make was deleted before the vehicle could be saved.");
        ModelState.AddModelError(nameof(Car.MakeId), MakeError);
        return true;
    }
}
