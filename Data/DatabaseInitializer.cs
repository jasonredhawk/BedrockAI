using Microsoft.EntityFrameworkCore;

namespace BedrockAI.Data;

public class DatabaseInitializer
{
    private readonly ApplicationDbContext _context;
    private readonly DatabaseSeeder _seeder;

    public DatabaseInitializer(ApplicationDbContext context, DatabaseSeeder seeder)
    {
        _context = context;
        _seeder = seeder;
    }

    public async Task InitializeAsync()
    {
        await _context.Database.EnsureCreatedAsync();
        await _seeder.SeedAsync();
    }
}
