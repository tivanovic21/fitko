using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Fitko.Data;

public class FitkoDbContextFactory : IDesignTimeDbContextFactory<FitkoDbContext>
{
    public FitkoDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FitkoDbContext>();
        optionsBuilder.UseSqlite("Data Source=../fitko.db");

        return new FitkoDbContext(optionsBuilder.Options);
    }
}
