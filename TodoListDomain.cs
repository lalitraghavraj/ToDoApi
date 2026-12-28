using System;
namespace ToDo.Domain.DomainEntity
{
    public class TodoListDomain
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}