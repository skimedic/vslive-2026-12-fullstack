// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Delete.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Web.Areas.Admin.Pages.Makes;

public class DeleteModel(IAppLogger appLogger, IMakeRepo repo) : BasePageModel<Make>(appLogger, repo, "Delete Make")
{
    public void OnGet(int? id) => GetOneEntity(id);
    public IActionResult OnPost(int id) => DeleteOneEntity(id);
}