// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor.Models - ServiceCollectionExtensions.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Models.Validation;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddModelValidation(this IServiceCollection services) => services.AddValidation();
}