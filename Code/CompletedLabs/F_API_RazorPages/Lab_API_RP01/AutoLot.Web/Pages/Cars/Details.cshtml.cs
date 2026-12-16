// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Details.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Web.Pages.Cars;

public class DetailsModel(IAppLogger appLogger, ICarDataService carDataService) : BasePageModel<Car>(appLogger, carDataService, "Vehicle Details")
{
    public Task OnGetAsync(int? id) => GetOneEntityAsync(id);
}