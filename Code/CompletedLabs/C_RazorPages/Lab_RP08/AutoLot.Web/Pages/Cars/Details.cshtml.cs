// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Details.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Web.Pages.Cars;

public class DetailsModel(IAppLogger appLogger, ICarRepo repo) : BasePageModel<Car>(appLogger, repo, "Vehicle Details")
{
    public void OnGet(int? id)
    {
        GetOneEntity(id);
    }
}