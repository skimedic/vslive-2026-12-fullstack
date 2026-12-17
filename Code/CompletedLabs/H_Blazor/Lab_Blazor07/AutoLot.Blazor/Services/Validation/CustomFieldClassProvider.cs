// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - CustomFieldClassProvider.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services.Validation;

internal class CustomFieldClassProvider : FieldCssClassProvider
{
    public override string GetFieldCssClass(
        EditContext editContext,
        in FieldIdentifier fieldIdentifier) =>
        editContext.IsValid(fieldIdentifier) ? "validField" : "invalidField";
}
