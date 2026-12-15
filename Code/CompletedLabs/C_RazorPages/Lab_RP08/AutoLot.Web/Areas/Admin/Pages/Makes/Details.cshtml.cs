// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Details.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/26
// ==================================

namespace AutoLot.Web.Areas.Admin.Pages.Makes;

public class DetailsModel(IAppLogger appLogger, IMakeRepo makeRepo)
    : BasePageModel<Make>(appLogger, makeRepo, "Make Details")
{
    public void OnGet(int? id) => GetOneEntity(id);
}