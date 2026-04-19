using AutoMapper;
using Data_Access.Mapping.Cooperativa;
using Microsoft.Extensions.DependencyInjection;

namespace Data_Access.Mapping;

/// <summary>
/// Extensión de IServiceCollection para registrar todos los perfiles de AutoMapper
/// de la capa de Data Access.
/// </summary>
public static class MappingExtensions
{
    /// <summary>
    /// Registra todos los perfiles de AutoMapper de la capa Data_Access en el contenedor de DI.
    /// </summary>
    /// <param name="services">Contenedor de servicios.</param>
    /// <returns>El contenedor de servicios para encadenamiento de fluido.</returns>
    public static IServiceCollection AddDataAccessMapping(this IServiceCollection services)
    {
        // Registrar todos los perfiles de Cooperativa
        services.AddCooperativaMappingProfiles();

        return services;
    }
}
