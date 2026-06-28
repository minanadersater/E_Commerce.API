using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace E_Commerce.API.Extentions
{
    public static class ProgramExtentions
    {
        //public static async Task MigrationAndSeedAsync(this WebApplication app)
        //{
        //    var scope = app.Services.CreateScope();
        //    var DbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
        //    var catalogLogger = scope.ServiceProvider.GetRequiredService<ILogger<CatalogDataSeeder>>();

        //    var pending = await DbContext.Database.GetPendingMigrationsAsync();

        //    if(pending.Count()>0) 
        //        await DbContext.Database.MigrateAsync();

        //    CatalogDataSeeder catalogDataSeeder = new CatalogDataSeeder(DbContext, catalogLogger);
        //    await catalogDataSeeder.SeedAsync();

        //}


        public static async Task MigrationAndSeedAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();// استخدم using برضو هنا
            var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var catalogLogger = scope.ServiceProvider.GetRequiredService<ILogger<CatalogDataSeeder>>();

            await dbContext.Database.MigrateAsync(); // بدون شرط، آمن دايمًا

            var catalogDataSeeder = new CatalogDataSeeder(dbContext, catalogLogger);
            await catalogDataSeeder.SeedAsync();
        }
    }
}
