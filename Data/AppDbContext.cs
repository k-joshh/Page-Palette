using Microsoft.EntityFrameworkCore;

namespace Page___Palette.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

}