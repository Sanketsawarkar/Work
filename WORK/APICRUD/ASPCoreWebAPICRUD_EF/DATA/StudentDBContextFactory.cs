using ASPCoreWebAPICRUD_EF.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;



public class StudentDBContextFactory : IDesignTimeDbContextFactory<CodeFirstDbContext>
{
    public CodeFirstDbContext CreateDbContext(string[] args)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<CodeFirstDbContext>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("dbcs"));

        return new CodeFirstDbContext(optionsBuilder.Options);
    }
}
