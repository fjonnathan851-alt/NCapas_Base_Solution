using Data_Access.Context;
using Data_Access.Mapping.Cooperativa;
using Data_Access.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Domain_Layer.Cooperativa.Interfaces.Repositories;
namespace Data_Access.DependencyInjection
{
    public static class DataAccessDependencyInjection
    {
        public static IServiceCollection AddDataLayer(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<CooperativaDatabaseContext>(options =>
                options.UseSqlServer(connectionString)
            );

            services.AddScoped<IPersonaRepository, PersonaRepository>();
            services.AddAutoMapper(cfg => { }, typeof(PersonaMappingProfile));

            return services;
        }
    }
}
