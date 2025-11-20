using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications;

namespace Talabat.Core.Interfaces
{
        public interface IGenericRepository<T> where T : BaseEntity<int>
        {
            // Basic CRUD Operations
            Task<IReadOnlyList<T>> GetAllAsync();
            Task<T> GetByIdAsync(int id);
            Task<T> AddAsync(T entity);
            Task<T> UpdateAsync(T entity);
            Task<bool> DeleteAsync(T entity);

            // Specification Pattern Methods
            Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec);
            Task<T> GetByIdWithSpecAsync(ISpecification<T> spec);
            Task<int> GetCountWithSpecAsync(ISpecification<T> spec);
        }
    }
