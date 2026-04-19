using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Data_Access.Mapping.Cooperativa;

/// <summary>
/// Extensión de IServiceCollection para registrar los perfiles de AutoMapper
/// de la capa de Data Access (Cooperativa).
/// </summary>
public static class MappingExtensions
{
    /// <summary>
    /// Registra todos los perfiles de AutoMapper de Cooperativa en el contenedor de DI.
    /// </summary>
    /// <param name="services">Contenedor de servicios.</param>
    /// <returns>El contenedor de servicios para encadenamiento de fluido.</returns>
    public static IServiceCollection AddCooperativaMappingProfiles(this IServiceCollection services)
    {
        services.AddAutoMapper(config =>
        {
            config.AddProfile<PersonaMappingProfile>();
            config.AddProfile<CiudadMappingProfile>();
            config.AddProfile<AgenciaMappingProfile>();
            config.AddProfile<ClienteMappingProfile>();
            config.AddProfile<EmpleadoMappingProfile>();
            config.AddProfile<TipoCreditoMappingProfile>();
            config.AddProfile<TipoCuentaMappingProfile>();
            config.AddProfile<TipoTransaccionMappingProfile>();
            config.AddProfile<CreditoMappingProfile>();
            config.AddProfile<CuentaMappingProfile>();
            config.AddProfile<TransaccionMappingProfile>();
            config.AddProfile<CreditoDetalleCuotaMappingProfile>();
        });

        return services;
    }
}
