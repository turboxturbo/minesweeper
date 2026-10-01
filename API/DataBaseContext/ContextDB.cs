using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.DataBaseContext;

public class ContextDB : DbContext
{
    public ContextDB(DbContextOptions<ContextDB> options) : base(options)
    {
    }
    
    public DbSet<Users> Users { get; set; }
    public DbSet<Games> Games { get; set; }
    public DbSet<FieldSizes> FieldSizes { get; set; }
    public DbSet<Difficulties> Difficulties { get; set; }

}
