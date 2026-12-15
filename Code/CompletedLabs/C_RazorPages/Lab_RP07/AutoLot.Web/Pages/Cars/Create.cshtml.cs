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