// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - MakeApiServiceWrapper.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services.ApiWrapper;

public class MakeApiServiceWrapper(HttpClient client, IOptions<ApiServiceSettings> apiSettingsSnapshot)
    : ApiServiceWrapperBase<Make>(client, apiSettingsSnapshot, apiSettingsSnapshot.Value.MakeBaseUri), IMakeApiServiceWrapper
{
}