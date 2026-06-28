using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<String, object> _Repos = [];
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
           var TypeName = typeof(TEntity).Name;
            if (_Repos.TryGetValue(TypeName,out object OldRepos))
            {
                return (IGenericRepository<TEntity, TKey>)OldRepos;
            }
            var NewRepos = new GenericRepository<TEntity, TKey>(dbContext);
            _Repos[TypeName] = NewRepos;
            return NewRepos;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
           return await dbContext.SaveChangesAsync(ct);
        }
    }
}
