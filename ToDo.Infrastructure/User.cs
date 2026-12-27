using System;
using System.Collections.Generic;
using System.Text;
using ToDo.Infrastructure.Persistance.Entity;

namespace ToDo.Infrastructure
{
    public class User : BaseAuditableEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    }
}
