using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad Agencia.
/// </summary>
public interface IAgenciaRepository
{
    Task<Agencia?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Agencia>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Agencia>> GetByCiudadIdAsync(int ciudadId, CancellationToken cancellationToken = default);
    Task AddAsync(Agencia agencia, CancellationToken cancellationToken = default);
    Task UpdateAsync(Agencia agencia, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de Agencia.
/// </summary>
public class AgenciaRepository : IAgenciaRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public AgenciaRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<Agencia?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var agenciaData = await _context.Agencia
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AgenciaId == id, cancellationToken);

        return agenciaData is null ? null : _mapper.Map<Agencia>(agenciaData);
    }

    public async Task<IEnumerable<Agencia>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var agenciasData = await _context.Agencia
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Agencia>>(agenciasData);
    }

    public async Task<IEnumerable<Agencia>> GetByCiudadIdAsync(int ciudadId, CancellationToken cancellationToken = default)
    {
        if (ciudadId <= 0)
            throw new ArgumentException("El CiudadId debe ser mayor a 0", nameof(ciudadId));

        var agenciasData = await _context.Agencia
            .Where(a => a.CiudadId == ciudadId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Agencia>>(agenciasData);
    }

    public async Task AddAsync(Agencia agencia, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(agencia, nameof(agencia));

        var agenciaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Agencium>(agencia);
        _context.Agencia.Add(agenciaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Agencia agencia, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(agencia, nameof(agencia));

        var agenciaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Agencium>(agencia);
        _context.Agencia.Update(agenciaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var agenciaData = await _context.Agencia.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (agenciaData is null)
            return;

        _context.Agencia.Remove(agenciaData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
