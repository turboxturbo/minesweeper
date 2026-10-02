using API.DataBaseContext;
using API.Controllers;
using API.DTO_s;
using API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Services;

public class APIServices : APIInterfaces
{
    private readonly ContextDB _db;
    private readonly IPasswordHasher<Users> _passwordHasher;
    public APIServices(ContextDB db, IPasswordHasher<Users> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<IActionResult> Authentication(AuthReq request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == request.Login);
        if (user == null)
        {
            return new NotFoundObjectResult(new { status = false, message = "Такого пользователя нет" });
        }

        var password = _passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);
        if (password == PasswordVerificationResult.Failed)
        {
            return new BadRequestObjectResult(new { status = false, message = "Неверный пароль" });
        }
        return new OkObjectResult(new { status = true, userId = user.IdUser });
    }

    public async Task<IActionResult> Registration(RegReq request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Login == request.Login);
        if (user != null)
        {
            return new BadRequestObjectResult(new { status = false, message = "Такой пользователь уже есть" });
        }

        try
        {
            var newuser = new Users
            {
                Login = request.Login,
            };

            newuser.Password = _passwordHasher.HashPassword(newuser, request.Password);

            await _db.Users.AddAsync(newuser);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return new BadRequestObjectResult(new { status = false, message = "Ошика создания пользователя" });

        }
        
        return new OkObjectResult(new { status = true });
    }

    public async Task<IActionResult> CreateGame(CreateGameReq request)
    {
        var cellsCount = request.Rows * request.Cols;
        if (request.MineMap.Length != cellsCount || request.MineMap.Any(cell => cell is not ('0' or '1')))
        {
            return new BadRequestObjectResult(new { status = false, message = "Некорректная карта мин" });
        }

        var mineCount = request.MineMap.Count(cell => cell == '1');
        if (mineCount == 0 || mineCount >= cellsCount)
        {
            return new BadRequestObjectResult(new { status = false, message = "Количество мин должно быть корректным" });
        }

        if (!await _db.Users.AnyAsync(user => user.IdUser == request.UserId))
        {
            return new NotFoundObjectResult(new { status = false, message = "Пользователь не найден" });
        }

        var fieldSize = await _db.FieldSizes
            .FirstOrDefaultAsync(size => size.Rows == request.Rows && size.Cols == request.Cols);
        if (fieldSize is null)
        {
            fieldSize = new FieldSizes { Rows = request.Rows, Cols = request.Cols };
            _db.FieldSizes.Add(fieldSize);
        }

        var difficulty = await _db.Difficulties
            .FirstOrDefaultAsync(item => item.Difficulty == request.Difficulty);
        if (difficulty is null)
        {
            difficulty = new Difficulties { Difficulty = request.Difficulty };
            _db.Difficulties.Add(difficulty);
        }

        var game = new Games
        {
            IdUser = request.UserId,
            FieldSize = fieldSize,
            Difficulties = difficulty,
            Status = request.Status,
            PlayedAt = DateTime.UtcNow,
            CompletionTimeSeconds = request.CompletionTimeSeconds,
            MineMap = request.MineMap
        };

        _db.Games.Add(game);
        await _db.SaveChangesAsync();

        return new CreatedAtActionResult(
            nameof(APIController.GetGame),
            "API",
            new { gameId = game.IdGame },
            new { status = true, gameId = game.IdGame });
    }

    public async Task<IActionResult> GetGame(int gameId)
    {
        var game = await _db.Games
            .AsNoTracking()
            .Include(item => item.FieldSize)
            .Include(item => item.Difficulties)
            .Where(item => item.IdGame == gameId)
            .Select(item => new
            {
                id = item.IdGame,
                userId = item.IdUser,
                rows = item.FieldSize.Rows,
                cols = item.FieldSize.Cols,
                difficulty = item.Difficulties.Difficulty,
                status = item.Status,
                playedAt = item.PlayedAt,
                completionTimeSeconds = item.CompletionTimeSeconds,
                mineMap = item.MineMap
            })
            .FirstOrDefaultAsync();

        return game is null
            ? new NotFoundObjectResult(new { status = false, message = "Игра не найдена" })
            : new OkObjectResult(game);
    }

    public async Task<IActionResult> GetLeaderboard(int rows, int cols)
    {
        if (rows <= 0 || cols <= 0)
        {
            return new BadRequestObjectResult(new { status = false, message = "Размер поля должен быть положительным." });
        }

        var leaderboard = await _db.Games
            .AsNoTracking()
            .Include(game => game.Users)
            .Include(game => game.FieldSize)
            .Where(game => game.Status && game.FieldSize.Rows == rows && game.FieldSize.Cols == cols)
            .OrderBy(game => game.CompletionTimeSeconds)
            .ThenBy(game => game.PlayedAt)
            .Take(10)
            .Select(game => new
            {
                id = game.IdGame,
                userId = game.IdUser,
                login = game.Users.Login,
                rows = game.FieldSize.Rows,
                cols = game.FieldSize.Cols,
                completionTimeSeconds = game.CompletionTimeSeconds,
                playedAt = game.PlayedAt
            })
            .ToListAsync();

        return new OkObjectResult(leaderboard);
    }

    public async Task<IActionResult> GetUserGames(int userId)
    {
        if (!await _db.Users.AnyAsync(user => user.IdUser == userId))
        {
            return new NotFoundObjectResult(new { status = false, message = "Пользователь не найден" });
        }

        var games = await _db.Games
            .AsNoTracking()
            .Include(game => game.FieldSize)
            .Include(game => game.Difficulties)
            .Where(game => game.IdUser == userId)
            .OrderByDescending(game => game.PlayedAt)
            .Select(game => new
            {
                id = game.IdGame,
                rows = game.FieldSize.Rows,
                cols = game.FieldSize.Cols,
                difficulty = game.Difficulties.Difficulty,
                status = game.Status,
                playedAt = game.PlayedAt,
                completionTimeSeconds = game.CompletionTimeSeconds
            })
            .ToListAsync();

        return new OkObjectResult(games);
    }

}
