using System;
namespace ToDo.Domain.DomainEntity
{
    public class TodoItemTagDomain
    {
        public Guid Id { get; set; }
        public Guid TodoItemId { get; set; }
        public TodoItem TodoItem { get; set; }

        public Guid TagId { get; set; }
        public Tag Tag { get; set; }
    }
}
