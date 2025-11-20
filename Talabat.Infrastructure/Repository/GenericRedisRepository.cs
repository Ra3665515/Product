using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;



namespace Talabat.Infrastructure.Repository
{
    public class GenericRedisRepository<T> : IGenericRedisRepository<T> where T : BaseEntity<string>
    {
        private readonly IDatabase _database;
        private readonly string _collectionName;

        public GenericRedisRepository(IConnectionMultiplexer connectionMultiplexer)
        {
            _database = connectionMultiplexer.GetDatabase();
            _collectionName = typeof(T).Name.ToLower(); // e.g., "product", "category"
        }

        private string GetKey(string id) => $"{_collectionName}:{id}";

        public async Task<T> GetByIdAsync(string id)
        {
            try
            {
                var key = GetKey(id);
                var value = await _database.StringGetAsync(key);

                if (value.IsNullOrEmpty)
                    return null;

                return JsonSerializer.Deserialize<T>(value);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving {_collectionName} with id {id}", ex);
            }
        }

        public async Task<T> AddOrUpdateAsync(T entity)
        {
            try
            {
                var key = GetKey(entity.Id);
                var serializedEntity = JsonSerializer.Serialize(entity);

                var success = await _database.StringSetAsync(key, serializedEntity, TimeSpan.FromDays(30));

                if (!success)
                    throw new Exception($"Failed to save {_collectionName} with id {entity.Id}");

                return entity;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving {_collectionName} with id {entity.Id}", ex);
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            try
            {
                var key = GetKey(id);
                return await _database.KeyDeleteAsync(key);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting {_collectionName} with id {id}", ex);
            }
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            try
            {
                var pattern = $"{_collectionName}:*";
                var server = _database.Multiplexer.GetServer(_database.Multiplexer.GetEndPoints().First());
                var keys = server.Keys(pattern: pattern).ToArray();

                var tasks = keys.Select(key => _database.StringGetAsync(key));
                var values = await Task.WhenAll(tasks);

                var entities = values
                    .Where(value => !value.IsNullOrEmpty)
                    .Select(value => JsonSerializer.Deserialize<T>(value))
                    .ToList();

                return entities.AsReadOnly();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving all {_collectionName} entities", ex);
            }
        }

        public async Task<bool> ExistsAsync(string id)
        {
            try
            {
                var key = GetKey(id);
                return await _database.KeyExistsAsync(key);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking existence of {_collectionName} with id {id}", ex);
            }
        }
    }
}
