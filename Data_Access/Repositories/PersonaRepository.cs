using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Criteria;
using Domain_Layer.Cooperativa.Entities;
using Domain_Layer.Cooperativa.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Implementación del repositorio de Persona.
/// Maneja la persistencia de la entidad Persona mapeando entre la capa de datos y la capa de dominio.
/// </summary>
public class PersonaRepository : IPersonaRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public PersonaRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    /// <summary>
    /// Obtiene una persona por su identificador.
    /// </summary>
    public async Task<Persona?> GetByIdAsync(long id)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var personaData = await _context.Personas
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PersonaId == id);

        if (personaData is null)
            return null;

        return _mapper.Map<Persona>(personaData);
    }

    /// <summary>
    /// Obtiene una lista de personas según los criterios de filtro.
    /// </summary>
    public async Task<List<Persona>> GetListByFiltroAsync(PersonaFiltro filtro)
    {
        ArgumentNullException.ThrowIfNull(filtro, nameof(filtro));

        var query = _context.Personas.AsNoTracking();

        // Aplicar filtros si están especificados
        if (!string.IsNullOrWhiteSpace(filtro.NroIdentificacion))
        {
            query = query.Where(p => p.PersonaNroIdentificacion.Contains(filtro.NroIdentificacion));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Nombres))
        {
            query = query.Where(p => p.PersonaNombres.Contains(filtro.Nombres));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Apellidos))
        {
            query = query.Where(p => p.PersonaApellidos.Contains(filtro.Apellidos));
        }

        if (!string.IsNullOrWhiteSpace(filtro.Telefono))
        {
            query = query.Where(p => p.PersonaTelefono.Contains(filtro.Telefono));
        }

        var personasData = await query.ToListAsync();

        return _mapper.Map<List<Persona>>(personasData);
    }

    /// <summary>
    /// Agrega una nueva persona.
    /// </summary>
    public async Task AddAsync(Persona persona)
    {
        ArgumentNullException.ThrowIfNull(persona, nameof(persona));

        var personaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Persona>(persona);

        _context.Personas.Add(personaData);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Actualiza una persona existente.
    /// </summary>
    public async Task UpdateAsync(Persona persona)
    {
        ArgumentNullException.ThrowIfNull(persona, nameof(persona));

        var personaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Persona>(persona);

        _context.Personas.Update(personaData);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Elimina una persona por su identificador.
    /// </summary>
    public async Task DeleteAsync(long id)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var personaData = await _context.Personas.FirstOrDefaultAsync(p => p.PersonaId == id);

        if (personaData is not null)
        {
            _context.Personas.Remove(personaData);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Verifica si existe una persona con el identificador especificado.
    /// </summary>
    public async Task<bool> ExistsAsync(long id)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        return await _context.Personas.AnyAsync(p => p.PersonaId == id);
    }
}
