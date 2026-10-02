using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using MinesweeperDesktop.DTO_s;

namespace MinesweeperDesktop;

public class APIService
{
    private readonly HttpClient _httpClient;
    public APIService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AuthResp> Auth(AuthReq authReq)
    {
        return await SendAuthRequest("API/auth/login", authReq);
    }

    public async Task<AuthResp> Register(AuthReq authReq)
    {
        return await SendAuthRequest("API/auth/register", authReq);
    }

    public async Task<bool> CreateGame(CreateGameReq game)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("API/games", game);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    public async Task<List<GameListItem>?> GetUserGames(int userId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<GameListItem>>(
                $"API/users/{userId}/games",
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async Task<GameDetails?> GetGame(int gameId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<GameDetails>(
                $"API/games/{gameId}",
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public async Task<List<LeaderboardEntry>?> GetLeaderboard(int rows, int cols)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<LeaderboardEntry>>(
                $"API/leaderboard?rows={rows}&cols={cols}",
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private async Task<AuthResp> SendAuthRequest(string path, AuthReq authReq)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(path, authReq);
            var content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
                return new AuthResp { Message = "Сервер вернул пустой ответ." };

            var result = JsonSerializer.Deserialize<AuthResp>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return result ?? new AuthResp { Message = "Не удалось прочитать ответ API." };
        }
        catch (HttpRequestException)
        {
            return new AuthResp { Message = "Не удалось подключиться к API." };
        }
        catch (JsonException)
        {
            return new AuthResp { Message = "API вернул ответ в неверном формате." };
        }
    }
}
