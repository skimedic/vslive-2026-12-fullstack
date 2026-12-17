// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - LocalStorageService.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services.Storage;

public class LocalStorageService<TItem>(IJSRuntime jsRuntime) : IBrowserStorageService<TItem>
{
    public async Task SetItemAsync(string key,
        TItem item)
    {
        await jsRuntime.InvokeVoidAsync("skimedicInterop.setLocalStorage", key, JsonSerializer.Serialize(item)).ConfigureAwait(false);
    }

    public async Task<TItem> GetItemAsync(string key)
    {
        var json = await jsRuntime.InvokeAsync<string>("skimedicInterop.getLocalStorage", key).ConfigureAwait(false);
        return json == null
            ? default
            : JsonSerializer.Deserialize<TItem>(json);
    }
}