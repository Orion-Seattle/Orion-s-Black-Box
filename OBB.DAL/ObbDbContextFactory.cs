using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OBB.DAL;

/// <summary>Нужна только инструментам dotnet ef.</summary>
public class ObbDbContextFactory : IDesignTimeDbContextFactory<ObbDbContext>
{
    public ObbDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<ObbDbContext>().UseSqlite("Data Source=obb.db").Options);
}
