// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - CarApiServiceWrapper.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services.ApiWrapper;

public class CarApiServiceWrapper(HttpClient client, IOptions<ApiServiceSettings> apiSettingsSnapshot)
    : ApiServiceWrapperBase<Car>(client, apiSettingsSnapshot, apiSettingsSnapshot.Value.CarBaseUri), ICarApiServiceWrapper
{
    public async Task<IEnumerable<Car>> GetCarsByMakeAsync(int id)
    {
        var response = await Client.GetAsync($"{ApiSettings.BaseUri}{ApiSettings.CarBaseUri}/bymake/{id}?v={ApiVersion}");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<IEnumerable<Car>>(JsonOptions);
        return result;
    }
}