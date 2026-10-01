using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices.JavaScript;

namespace API.Models;

public class Users
{
    [Key]
    public int IdUser { get; set; }
    [StringLength(50)]
    public string Login { get; set; } = string.Empty;
    [StringLength(300)]
    public string Password { get; set; } = string.Empty;
    public ICollection<Games> Games { get; set; } = new List<Games>();
}

public class Games
{
    [Key]
    public int IdGame { get; set; }
    public int IdUser { get; set; }
    [ForeignKey(nameof(IdUser))]
    public Users Users { get; set; } = new Users();
    public int IdFieldSize { get; set; }
    [ForeignKey(nameof(IdFieldSize))]
    public FieldSizes FieldSize { get; set; } = new FieldSizes();
    public bool Status  { get; set; }
    public DateTime PlayedAt { get; set; }
    public int CompletionTimeSeconds { get; set; } 
    public string MineMap { get; set; } = string.Empty;
    public int IdDifficulty { get; set; }
    [ForeignKey(nameof(IdDifficulty))]
    public Difficulties  Difficulties { get; set; } = new Difficulties();
}

public class FieldSizes
{
    [Key]
    public int IdFieldSize { get; set; }
    public int Rows { get; set; }
    public int Cols { get; set; }
    public ICollection<Games> Games { get; set; } = new List<Games>();
}

public class Difficulties
{
    [Key]
    public int IdDifficulty { get; set; }
    public double Difficulty { get; set; }
    public ICollection<Games> Games { get; set; } = new List<Games>();
}