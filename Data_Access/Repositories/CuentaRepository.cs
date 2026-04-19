using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad Cuenta.
/// </summary>
public interface ICuentaRepository
{
    Task<Cuenta?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cuenta>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Cuenta>> GetByPersonaIdAsync(long personaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cuenta>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cuenta>> GetActivasAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Cuenta cuenta, CancellationToken cancellationToken = default);
    Task UpdateAsync(Cuenta cuenta, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de Cuenta.
/// </summary>
public class CuentaRepository : ICuentaRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public CuentaRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<Cuenta?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var cuentaData = await _context.Cuenta
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CuentaId == id, cancellationToken);

        return cuentaData is null ? null : _mapper.Map<Cuenta>(cuentaData);
    }

    public async Task<IEnumerable<Cuenta>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cuentasData = await _context.Cuenta
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Cuenta>>(cuentasData);
    }

    public async Task<IEnumerable<Cuenta>> GetByPersonaIdAsync(long personaId, CancellationToken cancellationToken = default)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));

        var cuentasData = await _context.Cuenta
            .Where(c => c.PersonaId == personaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Cuenta>>(cuentasData);
    }

    public async Task<IEnumerable<Cuenta>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default)
    {
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));

        var cuentasData = await _context.Cuenta
            .Where(c => c.AgenciaId == agenciaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Cuenta>>(cuentasData);
    }

    public async Task<IEnumerable<Cuenta>> GetActivasAsync(CancellationToken cancellationToken = default)
    {
        var cuentasData = await _context.Cuenta
            .Where(c => c.CuentaActiva)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Cuenta>>(cuentasData);
    }

    public async Task AddAsync(Cuenta cuenta, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cuenta, nameof(cuenta));

        var cuentaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Cuentum>(cuenta);
        _context.Cuenta.Add(cuentaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Cuenta cuenta, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cuenta, nameof(cuenta));

        var cuentaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Cuentum>(cuenta);
        _context.Cuenta.Update(cuentaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var cuentaData = await _context.Cuenta.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (cuentaData is null)
            return;

        _context.Cuenta.Remove(cuentaData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
