// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor - ApiServiceWrapperBase.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Services.ApiWrapper.Base;

public abstract class ApiServiceWrapperBase<TEntity> : IApiServiceWrapperBase<TEntity>
    where TEntity : BaseEntity, new()
{
    protected readonly HttpClient Client;
    private readonly string _endPoint;
    protected readonly ApiServiceSettings ApiSettings;
    protected readonly string ApiVersion;

    protected readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        AllowTrailingCommas = true,
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = null,
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    protected ApiServiceWrapperBase(HttpClient client,
        IOptions<ApiServiceSettings> apiSettingsSnapshot,
        string endPoint)
    {
        Client = client;
        _endPoint = endPoint;
        ApiSettings = apiSettingsSnapshot.Value;
        client.BaseAddress = new Uri(ApiSettings.BaseUri);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/problem+json"));
        ApiVersion = ApiSettings.ApiVersion;
    }

    internal async Task<HttpResponseMessage> PostAsJsonAsync(string uri,
        string json) =>
        await Client.PostAsync(uri, new StringContent(json, Encoding.UTF8, "application/json")).ConfigureAwait(false);

    internal async Task<HttpResponseMessage> PutAsJsonAsync(string uri,
        string json) =>
        await Client.PutAsync(uri, new StringContent(json, Encoding.UTF8, "application/json")).ConfigureAwait(false);

    internal async Task<HttpResponseMessage> DeleteAsJsonAsync(string uri,
        string json)
    {
        HttpRequestMessage request = new HttpRequestMessage
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
            Method = HttpMethod.Delete,
            RequestUri = new Uri(uri)
        };
        return await Client.SendAsync(request).ConfigureAwait(false);
    }

    public async Task<IEnumerable<TEntity>> GetAllEntitiesAsync()
    {
        var response = await Client.GetAsync($"{ApiSettings.BaseUri}{_endPoint}?v={ApiVersion}").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<IEnumerable<TEntity>>(JsonOptions).ConfigureAwait(false);
        return result;
    }

    public async Task<TEntity> GetEntityAsync(int id)
    {
        var response = await Client.GetAsync($"{ApiSettings.BaseUri}{_endPoint}/{id}?v={ApiVersion}").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<TEntity>(JsonOptions).ConfigureAwait(false);
        return result;
    }

    public async Task<TEntity> AddEntityAsync(TEntity entity)
    {
        var response = await PostAsJsonAsync($"{ApiSettings.BaseUri}{_endPoint}?v={ApiVersion}", JsonSerializer.Serialize(entity, JsonOptions)).ConfigureAwait(false);
        await EnsureWriteSucceededAsync(response).ConfigureAwait(false);
        var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidDataException("The create response did not contain the created entity. The entity may have been created.");
        }

        var created = JsonSerializer.Deserialize<TEntity>(content, JsonOptions);
        if (created is null || created.Id <= 0)
        {
            throw new InvalidDataException("The create response did not contain an entity with a valid ID. The entity may have been created.");
        }

        return created;
    }

    public async Task<TEntity> UpdateEntityAsync(TEntity entity)
    {
        var response = await PutAsJsonAsync($"{ApiSettings.BaseUri}{_endPoint}/{entity.Id}?v={ApiVersion}", JsonSerializer.Serialize(entity, JsonOptions)).ConfigureAwait(false);
        await EnsureWriteSucceededAsync(response).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TEntity>(JsonOptions).ConfigureAwait(false) ?? await GetEntityAsync(entity.Id).ConfigureAwait(false);
    }

    private async Task EnsureWriteSucceededAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.BadRequest &&
            string.Equals(response.Content.Headers.ContentType?.MediaType, "application/problem+json", StringComparison.OrdinalIgnoreCase))
        {
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblem>(JsonOptions).ConfigureAwait(false);
            if (problem?.Errors is { Count: > 0 })
            {
                throw new ApiValidationException(problem.Errors);
            }
        }

        response.EnsureSuccessStatusCode();
    }

    private sealed class ValidationProblem
    {
        public Dictionary<string, string[]> Errors { get; init; }
    }

    public async Task DeleteEntityAsync(TEntity entity)
    {
        var response = await DeleteAsJsonAsync($"{ApiSettings.BaseUri}{_endPoint}/{entity.Id}?v={ApiVersion}", JsonSerializer.Serialize(entity, JsonOptions)).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }
}