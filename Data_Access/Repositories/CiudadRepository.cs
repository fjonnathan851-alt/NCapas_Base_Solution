using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad Ciudad.
/// Define los contratos de acceso a datos para la entidad Ciudad del dominio.
/// </summary>
public interface ICiudadRepository
{
    /// <summary>
    /// Obtiene una ciudad por su identificador.
    /// </summary>
    Task<Ciudad?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todas las ciudades.
    /// </summary>
    Task<IEnumerable<Ciudad>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega una nueva ciudad.
    /// </summary>
    Task AddAsync(Ciudad ciudad, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza una ciudad existente.
    /// </summary>
    Task UpdateAsync(Ciudad ciudad, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una ciudad por su identificador.
    /// </summary>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de Ciudad.
/// Maneja la persistencia de la entidad Ciudad mapeando entre la capa de datos y la capa de dominio.
/// </summary>
public class CiudadRepository : ICiudadRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public CiudadRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<Ciudad?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var ciudadData = await _context.Ciudads
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CiudadId == id, cancellationToken);

        if (ciudadData is null)
            return null;

        return _mapper.Map<Ciudad>(ciudadData);
    }

    public async Task<IEnumerable<Ciudad>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var ciudadesData = await _context.Ciudads
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Ciudad>>(ciudadesData);
    }

    public async Task AddAsync(Ciudad ciudad, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ciudad, nameof(ciudad));

        var ciudadData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Ciudad>(ciudad);
        _context.Ciudads.Add(ciudadData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Ciudad ciudad, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ciudad, nameof(ciudad));

        var ciudadData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Ciudad>(ciudad);
        _context.Ciudads.Update(ciudadData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var ciudadData = await _context.Ciudads.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (ciudadData is null)
            return;

        _context.Ciudads.Remove(ciudadData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
