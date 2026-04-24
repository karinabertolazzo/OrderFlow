using System.Net.Http.Json;

namespace Order.API.Services;

public class UserService
{
    private readonly HttpClient _httpClient;

    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> UserExists(Guid userId)
    {
        var response = await _httpClient.GetAsync($"/api/users/{userId}");

        return response.IsSuccessStatusCode;
    }
}