using System;

namespace MinesweeperDesktop.DTO_s;

public class CreateGameReq
{
    public int UserId { get; set; }
    public int Rows { get; set; }
    public int Cols { get; set; }
    public double Difficulty { get; set; }
    public bool Status { get; set; }
    public int CompletionTimeSeconds { get; set; }
    public string MineMap { get; set; } = string.Empty;
}

public class GameListItem
{
    public int Id { get; set; }
    public int Rows { get; set; }
    public int Cols { get; set; }
    public double Difficulty { get; set; }
    public bool Status { get; set; }
    public DateTime PlayedAt { get; set; }
    public int CompletionTimeSeconds { get; set; }
}

public class GameDetails : GameListItem
{
    public string MineMap { get; set; } = string.Empty;
}

public class LeaderboardEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public int Rows { get; set; }
    public int Cols { get; set; }
    public int CompletionTimeSeconds { get; set; }
    public DateTime PlayedAt { get; set; }
}
