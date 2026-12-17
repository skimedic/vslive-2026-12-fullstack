// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - ApiValidationException.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services.ApiWrapper;

public class ApiValidationException(IReadOnlyDictionary<string, string[]> errors) : HttpRequestException("The API rejected the submitted values.", null, System.Net.HttpStatusCode.BadRequest)
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}