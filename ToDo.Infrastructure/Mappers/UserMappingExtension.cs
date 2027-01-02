using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using ToDo.Domain.DomainEntities;
using ToDo.Infrastructure.Persistance.Entities;

namespace ToDo.Infrastructure.Mappers
{
    public class UserMappingExtension:Profile
    {
        public UserMappingExtension()
                {
                 CreateMap<User, UserDomain>().ReverseMap();
                }
    }
}
