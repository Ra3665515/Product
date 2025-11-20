using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Interfaces
{
    public interface IRedisUnitOfWork
    {
        IGenericRedisRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity<string>;
        IDatabase Database { get; }
        Task<bool> SaveChangesAsync();
    }
}
