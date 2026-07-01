using E_Commerce.Domain.Contracts;
using E_CommerceAssignment.Domain.Common;
using E_CommerceAssignment.Infrastructure.Data;

namespace E_CommerceAssignment.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> repos = [];
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;
            if (repos.TryGetValue(typeName, out object? value))
                return (IGenericRepository<TEntity, TKey>)value;
            var Repo = new GenericRepository<TEntity, TKey>(dbContext);
            repos[typeName] = Repo;
            return Repo;
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await dbContext.SaveChangesAsync(ct);
    }
}
