using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Infrastructure.Repository.Data
{
    public class RedisUnitOfWork : IRedisUnitOfWork
    {
        private readonly IConnectionMultiplexer _connection;
        private readonly IDatabase _database;
        private readonly Hashtable _repositories;

        public IDatabase Database => _database;

        Microsoft.EntityFrameworkCore.Storage.IDatabase IRedisUnitOfWork.Database => throw new NotImplementedException();

        public RedisUnitOfWork(IConnectionMultiplexer connection)
        {
            _connection = connection;
            _database = connection.GetDatabase();
            _repositories = new Hashtable();
        }

        public IGenericRedisRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity<string>
        {
            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRedisRepository<>);
                var repositoryInstance = Activator.CreateInstance(
                    repositoryType.MakeGenericType(typeof(TEntity)), _connection);

                _repositories.Add(type, repositoryInstance);
            }

            return _repositories[type] as IGenericRedisRepository<TEntity>;
        }

        public Task<bool> SaveChangesAsync()
        {
            // Redis doesn't have transactions like EF, so we just return true
            return Task.FromResult(true);
        }
    }

}
