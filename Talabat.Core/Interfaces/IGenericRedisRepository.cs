using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Interfaces
{
    public interface IGenericRedisRepository<T> where T : BaseEntity<string>
    {
        Task<T> GetByIdAsync(string id);
        Task<T> AddOrUpdateAsync(T entity);
        Task<bool> DeleteAsync(string id);
    }
}
