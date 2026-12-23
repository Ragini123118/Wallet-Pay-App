using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WalletApp.Domain.DataContracts;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using WalletApp.Domain.ServiceContracts.Dto;
namespace WalletApp.IntegrationTests.Helpers;

public static class HttpClientExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static async Task<HttpResponseMessage> PostAsJsonWithAuth<T>(
        this HttpClient client, 
        string requestUri, 
        T value, 
        string jwtToken)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
        
        var json = JsonSerializer.Serialize(value, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        return await client.PostAsync(requestUri, content);
    }

    public static async Task<HttpResponseMessage> GetWithAuth(
        this HttpClient client, 
        string requestUri, 
        string jwtToken)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
        return await client.GetAsync(requestUri);
    }

    public static async Task<HttpResponseMessage> PostWithAuth(
        this HttpClient client, 
        string requestUri, 
        string jwtToken)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
        return await client.PostAsync(requestUri, null);
    }

    public static async Task<HttpResponseMessage> PutAsJsonWithAuth<T>(
        this HttpClient client, 
        string requestUri, 
        T value, 
        string jwtToken)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
        
        var json = JsonSerializer.Serialize(value, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        return await client.PutAsync(requestUri, content);
    }

    public static async Task<HttpResponseMessage> DeleteWithAuth(
        this HttpClient client, 
        string requestUri, 
        string jwtToken)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);
        return await client.DeleteAsync(requestUri);
    }

    public static async Task<T?> ReadAsJsonAsync<T>(this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrEmpty(content))
            return default;
            
        return JsonSerializer.Deserialize<T>(content, JsonOptions);
    }

    public static async Task<T?> ReadAsApiResponseAsync<T>(this HttpResponseMessage response)
        where T : class
    {
        var content = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrEmpty(content))
            return default;
            
        var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(content, JsonOptions);
        return apiResponse?.Data;
    }
}