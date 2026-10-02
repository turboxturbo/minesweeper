using API.DTO_s;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("[controller]")]
public class APIController : ControllerBase
{
    private readonly APIInterfaces _apiInterfaces;
    public APIController(APIInterfaces apiInterfaces)
    {
        _apiInterfaces = apiInterfaces;
    }

    [HttpPost("auth/login")]
    public async Task<IActionResult> Authentication(AuthReq request)
    {
        return await _apiInterfaces.Authentication(request);
    }

    [HttpPost("auth/register")]
    public async Task<IActionResult> Registration(RegReq request)
    {
        return await _apiInterfaces.Registration(request);
    }

    [HttpPost("games")]
    public async Task<IActionResult> CreateGame(CreateGameReq request)
    {
        return await _apiInterfaces.CreateGame(request);
    }

    [HttpGet("games/{gameId:int}")]
    public async Task<IActionResult> GetGame(int gameId)
    {
        return await _apiInterfaces.GetGame(gameId);
    }

    [HttpGet("leaderboard")]
    public async Task<IActionResult> GetLeaderboard([FromQuery] int rows, [FromQuery] int cols)
    {
        return await _apiInterfaces.GetLeaderboard(rows, cols);
    }

    [HttpGet("users/{userId:int}/games")]
    public async Task<IActionResult> GetUserGames(int userId)
    {
        return await _apiInterfaces.GetUserGames(userId);
    }
}
