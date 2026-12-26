using System;

namespace ToDo.Infrastructure.Persistance.Entity
{
    public class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
