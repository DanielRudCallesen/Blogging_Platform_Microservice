using MongoDB.Bson;
using MongoDB.Driver;
using Shared.Mongo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Mongo.Data
{
    internal sealed class MongoRepository<T> : IMongoRepository<T> where T : IEntity
    {
        public IMongoCollection<T> Collection { get; }

        public MongoRepository(IMongoDatabase database, string collectionName) => Collection = database.GetCollection<T>(collectionName);

        public async Task<T?> Get(string id, CancellationToken ct = default)
        {
            if (!ObjectId.TryParse(id, out var oid)) return default;
            var cursor = await Collection.FindAsync(x => x.Id == oid, cancellationToken: ct);
            return await cursor.FirstOrDefaultAsync(ct);
        }

        public Task Insert(T entity, CancellationToken ct = default) => Collection.InsertOneAsync(entity, cancellationToken: ct);

        public Task Replace(T entity, CancellationToken ct = default) => Collection.ReplaceOneAsync(x => x.Id == entity.Id, entity, cancellationToken: ct);

        public async Task<bool> Delete(string id, CancellationToken ct = default)
        {
            if (!ObjectId.TryParse(id, out var oid)) return false;
            var result = await Collection.DeleteOneAsync(x => x.Id == oid, ct);
            return result.DeletedCount > 0;
        }

        public async Task<(IReadOnlyList<T> Items, long Total)> Find(FilterDefinition<T> filter, int skip = 0, int limit = 50, CancellationToken ct = default)
        {
            var total = await Collection.CountDocumentsAsync(filter, cancellationToken: ct);
            var items = await Collection.Find(filter).Skip(skip).Limit(limit).ToListAsync(ct);
            return (items, total);
        }
    }
}
