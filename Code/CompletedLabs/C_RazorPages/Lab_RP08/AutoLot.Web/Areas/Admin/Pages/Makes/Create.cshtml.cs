// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Create.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Web.Areas.Admin.Pages.Makes;

public class CreateModel(IAppLogger appLogger, IMakeRepo makeRepo) : BasePageModel<Make>(appLogger, makeRepo, "Create Make")
{
    public void OnGet() => Entity = new Make();
    public IActionResult OnPost() => SaveOneEntity(BaseRepoInstance.Add);
}