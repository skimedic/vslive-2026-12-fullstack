// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Edit.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Web.Areas.Admin.Pages.Makes;

public class EditModel(IAppLogger appLogger, IMakeRepo repo) : BasePageModel<Make>(appLogger, repo, "Edit Make")
{
    public void OnGet(int? id) => GetOneEntity(id);
    public IActionResult OnPost() => SaveOneEntity(BaseRepoInstance.Update);
}