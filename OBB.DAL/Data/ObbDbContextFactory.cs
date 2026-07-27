using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace OBB.DAL.Data;

public class ObbDbContextFactory : IDesignTimeDbContextFactory<ObbDbContext>
{
    public ObbDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ObbDbContext>();

        optionsBuilder.UseSqlite("Data Source=obb.db");

        return new ObbDbContext(optionsBuilder.Options);
    }
}
