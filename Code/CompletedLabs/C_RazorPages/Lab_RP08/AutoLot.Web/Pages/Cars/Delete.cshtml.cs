// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Delete.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Web.Pages.Cars;

public class DeleteModel(IAppLogger appLogger, ICarRepo repo) : BasePageModel<Car>(appLogger, repo, "Delete Vehicle")
{
    public void OnGet(int? id)
    {
        GetOneEntity(id);
    }

    public IActionResult OnPost(int id) => DeleteOneEntity(id);
}