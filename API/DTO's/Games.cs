using System.ComponentModel.DataAnnotations;

namespace API.DTO_s;

public class CreateGameReq
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, 100)]
    public int Rows { get; set; }

    [Range(1, 100)]
    public int Cols { get; set; }

    [Range(0, 1)]
    public double Difficulty { get; set; }

    public bool Status { get; set; }

    [Range(0, int.MaxValue)]
    public int CompletionTimeSeconds { get; set; }

    [Required]
    [StringLength(10_000, MinimumLength = 1)]
    public string MineMap { get; set; } = string.Empty;
}
