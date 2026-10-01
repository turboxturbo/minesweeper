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
