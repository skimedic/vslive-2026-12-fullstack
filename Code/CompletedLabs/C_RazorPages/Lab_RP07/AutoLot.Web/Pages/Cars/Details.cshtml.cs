namespace AutoLot.Web.Pages.Cars;

public class DetailsModel(IAppLogger appLogger, ICarRepo repo) : BasePageModel<Car>(appLogger, repo, "Vehicle Details")
{
    public void OnGet(int? id)
    {
        GetOneEntity(id);
    }
}