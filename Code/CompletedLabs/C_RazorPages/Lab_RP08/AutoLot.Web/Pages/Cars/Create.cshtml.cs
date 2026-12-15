// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Create.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Web.Pages.Cars;

public class CreateModel(IAppLogger appLogger, ICarRepo repo, IMakeRepo makeRepo)
    : BasePageModel<Car>(appLogger, repo, "Create Vehicle")
{
    protected override void GetLookupValues()
    {
        LookupValues = new SelectList(makeRepo.GetAllAsListAsNoTracking().OrderBy(m => m.Name),
            nameof(Make.Id),
            nameof(Make.Name));
    }
    public void OnGet(int? id)
    {
        GetLookupValues();
        Entity = new Car();
    }
    public IActionResult OnPost() => SaveOneEntityWithLookup(repo.Add);
}