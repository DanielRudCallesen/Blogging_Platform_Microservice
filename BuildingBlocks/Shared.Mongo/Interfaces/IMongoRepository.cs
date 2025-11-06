using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Mongo.Interfaces
{
    public interface IMongoRepository<T> where T : IEntity
    {
        Task<T?> Get(string id, CancellationToken ct = default);
        Task Insert(T entity, CancellationToken ct = default);
        Task Replace(T entity, CancellationToken ct = default);
        Task<bool> Delete(string id, CancellationToken ct = default);
        Task<(IReadOnlyList<T> Items, long Total)> Find(FilterDefinition<T> filter, int skip = 0, int limit = 50, CancellationToken ct  = default);
        IMongoCollection<T> Collection {  get; }
    }
}
