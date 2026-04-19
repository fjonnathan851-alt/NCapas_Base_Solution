using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad Transaccion.
/// </summary>
public interface ITransaccionRepository
{
    Task<Transaccion?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Transaccion>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Transaccion>> GetByCuentaIdAsync(long cuentaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Transaccion>> GetByPersonaIdAsync(long personaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Transaccion>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default);
    Task AddAsync(Transaccion transaccion, CancellationToken cancellationToken = default);
    Task UpdateAsync(Transaccion transaccion, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de Transaccion.
/// </summary>
public class TransaccionRepository : ITransaccionRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public TransaccionRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<Transaccion?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var transaccionData = await _context.Transaccions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TransaccionId == id, cancellationToken);

        return transaccionData is null ? null : _mapper.Map<Transaccion>(transaccionData);
    }

    public async Task<IEnumerable<Transaccion>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var transaccionesData = await _context.Transaccions
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Transaccion>>(transaccionesData);
    }

    public async Task<IEnumerable<Transaccion>> GetByCuentaIdAsync(long cuentaId, CancellationToken cancellationToken = default)
    {
        if (cuentaId <= 0)
            throw new ArgumentException("El CuentaId debe ser mayor a 0", nameof(cuentaId));

        var transaccionesData = await _context.Transaccions
            .Where(t => t.CuentaId == cuentaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Transaccion>>(transaccionesData);
    }

    public async Task<IEnumerable<Transaccion>> GetByPersonaIdAsync(long personaId, CancellationToken cancellationToken = default)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));

        var transaccionesData = await _context.Transaccions
            .Where(t => t.PersonaId == personaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Transaccion>>(transaccionesData);
    }

    public async Task<IEnumerable<Transaccion>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default)
    {
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));

        var transaccionesData = await _context.Transaccions
            .Where(t => t.AgenciaId == agenciaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Transaccion>>(transaccionesData);
    }

    public async Task AddAsync(Transaccion transaccion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(transaccion, nameof(transaccion));

        var transaccionData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Transaccion>(transaccion);
        _context.Transaccions.Add(transaccionData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Transaccion transaccion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(transaccion, nameof(transaccion));

        var transaccionData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Transaccion>(transaccion);
        _context.Transaccions.Update(transaccionData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var transaccionData = await _context.Transaccions.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (transaccionData is null)
            return;

        _context.Transaccions.Remove(transaccionData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
