using API.DTO_s;
using API.Models;
using Microsoft.AspNetCore.Mvc;

namespace API;

public interface APIInterfaces
{
    Task<IActionResult> Authentication(AuthReq request);
    Task<IActionResult> Registration(RegReq request);
    Task<IActionResult> CreateGame(CreateGameReq request);
    Task<IActionResult> GetGame(int gameId);
    Task<IActionResult> GetLeaderboard(int rows, int cols);
    Task<IActionResult> GetUserGames(int userId);
}
