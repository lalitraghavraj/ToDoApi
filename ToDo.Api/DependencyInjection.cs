using Microsoft.EntityFrameworkCore;
using ToDo.Infrastructure;
using ToDo.Infrastructure.Persistance.Entities;


namespace ToDo.Api
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection service,IConfiguration configuration )
        {
            var connectionString = configuration.GetConnectionString("DatabaseConnection");
            service.AddDbContext<ToDoAppDbContext>(option =>
                {
                option.UseSqlServer(connectionString);

                });

            service.AddAutoMapper(typeof(InfraassemblyMarker).Assembly);  ///need to check Reflection 
            return service;
        }

        //public static IServiceCollection AddInfrastructure1(this IServiceCollection service, IConfiguration configuration)
        //{
        //    var connectionString = configuration.GetConnectionString("DatabaseConnection");
        //    service.AddDbContext<ToDoAppDbContext>(option =>
        //    {
        //        option.UseSqlServer(connectionString);

        //    });
        //    return service;
        //}


    }
}
