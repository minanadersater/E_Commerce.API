using E_Commerce.Domain.Contracts;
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

            var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");

            await seeder.SeedAsync();


           
            var Identityseeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");

            await Identityseeder.SeedAsync();


            // var DbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            //var CatalogLogger = scope.ServiceProvider.GetRequiredService<ILogger<CatalogDataSeeder>>();

            ////  await dbContext.Database.MigrateAsync(); // بدون شرط، آمن دايمًا
            //  //var pending = await dbContext.Database.GetAppliedMigrationsAsync();
            //  //if(pending.Count()>0 ) 
            //  //    await dbContext.Database.MigrateAsync();

            // var catalogDataSeeder = new CatalogDataSeeder(DbContext,CatalogLogger);



        }
    }
}
