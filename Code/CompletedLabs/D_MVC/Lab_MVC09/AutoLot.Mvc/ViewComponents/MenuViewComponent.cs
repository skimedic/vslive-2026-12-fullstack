// Copyright Information
// ==================================
// AutoLot - AutoLot.Mvc - MenuViewComponent.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/27
// ==================================

namespace AutoLot.Mvc.ViewComponents;

public class MenuViewComponent(IMakeDataService makeDataService) : ViewComponent
{
    //public IViewComponentResult Invoke()
    //{
    //    var makes = makeRepo.GetAllAsList() ?? [];
    //    return View("MenuView",makes);
    //}
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var makes = await makeDataService.GetAllAsync() ?? [];
        return View("MenuView", makes);
    }
}