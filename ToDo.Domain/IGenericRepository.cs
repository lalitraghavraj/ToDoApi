using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Domain.RepositoryInterface
{
    public interface IGenericRepository<TDomain> where TDomain : class
    {
        Task<TDomain> GetByIdAsync(Object id);
        Task<IEnumerable<TDomain>> GetAllAsync();
        Task AddAsync(TDomain domain);
        Task<int> CommitAsync();
    }
}
