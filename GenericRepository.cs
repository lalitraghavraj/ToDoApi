using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ToDo.Domain.RepositoryInterface;

namespace ToDo.Infrastructure.Repository
{
    public class GenericRepository<TDomain> : IGenericRepository<TDomain>
        where TDomain : class
    {
        public GenericRepository()
                {
                    
                }


        public Task<TDomain> GetByIdAsync(object id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<TDomain>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task AddAsync(TDomain domain)
        {
            throw new NotImplementedException();
        }

        public Task<int> CommitAsync()
        {
            throw new NotImplementedException();
        }
    }
}
