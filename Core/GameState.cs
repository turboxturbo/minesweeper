using System.ComponentModel;

namespace ClassLibrary1;

public enum GameState
{
    [Description("Игра идет")]
    Playing,
    [Description("Победа")]
    Win,
    [Description("Поражение")]
    Lose,
}