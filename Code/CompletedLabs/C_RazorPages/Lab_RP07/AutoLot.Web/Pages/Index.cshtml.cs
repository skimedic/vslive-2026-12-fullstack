// Copyright Information
// ==================================
// AutoLot - AutoLot.Web - Index.cshtml.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

namespace AutoLot.Web.Pages;

public class IndexModel(
    IAppLogger appLogger,
    IOptionsMonitor<DealerInfo> dealerOptionsSnapshot) : PageModel
{
    [BindProperty]
    public DealerInfo Entity { get; } = dealerOptionsSnapshot.CurrentValue;

    public void OnGet()
    {
        //appLogger.LogAppError("Test Error");
    }
}
