using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Seeding
{
    public class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {
                var pending = await dbContext.Database.GetAppliedMigrationsAsync();
                if (pending.Count() > 0)
                    await dbContext.Database.MigrateAsync();

                var SeedPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await SeedIfEmptyAsync<ProductBrand>(SeedPath, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType>(SeedPath, "types.json", ct);
                await SeedIfEmptyAsync<Product>(SeedPath, "products.json", ct);

                //await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to seed data");
                throw;
            }
        }
        private async Task SeedIfEmptyAsync<T>(String root,string fileName,CancellationToken ct)where T : class
        {
            var filePath = Path.Combine(root, fileName);
            if(!File.Exists(filePath))
            {
                logger.LogWarning($"Seed File Not Found{filePath}");
                return;
            }
            await using var Stream = File.OpenRead(filePath);
            var items =await JsonSerializer.DeserializeAsync<LinkedList<T>>(Stream,new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            },ct);

            if(items?.Count() > 0) 
                await dbContext.Set <T>().AddRangeAsync(items,ct);
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
