// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - Privacy.razor.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Pages;

public partial class Privacy
{
    [Parameter]
    public string RouteParameter { get; set; }

    [Parameter]
    [SupplyParameterFromQuery(Name = "QueryStringParam")]
    public string QueryStringParameter { get; set; }
}