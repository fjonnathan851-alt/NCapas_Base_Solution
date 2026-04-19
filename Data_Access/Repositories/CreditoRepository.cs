using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad Credito.
/// </summary>
public interface ICreditoRepository
{
    Task<Credito?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Credito>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Credito>> GetByCuentaIdAsync(long cuentaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Credito>> GetByPersonaIdAsync(long personaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Credito>> GetActivosAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Credito credito, CancellationToken cancellationToken = default);
    Task UpdateAsync(Credito credito, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de Credito.
/// </summary>
public class CreditoRepository : ICreditoRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public CreditoRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<Credito?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var creditoData = await _context.Creditos
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CreditoId == id, cancellationToken);

        return creditoData is null ? null : _mapper.Map<Credito>(creditoData);
    }

    public async Task<IEnumerable<Credito>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var creditosData = await _context.Creditos
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Credito>>(creditosData);
    }

    public async Task<IEnumerable<Credito>> GetByCuentaIdAsync(long cuentaId, CancellationToken cancellationToken = default)
    {
        if (cuentaId <= 0)
            throw new ArgumentException("El CuentaId debe ser mayor a 0", nameof(cuentaId));

        var creditosData = await _context.Creditos
            .Where(c => c.CuentaId == cuentaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Credito>>(creditosData);
    }

    public async Task<IEnumerable<Credito>> GetByPersonaIdAsync(long personaId, CancellationToken cancellationToken = default)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));

        var creditosData = await _context.Creditos
            .Where(c => c.PersonaId == personaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Credito>>(creditosData);
    }

    public async Task<IEnumerable<Credito>> GetActivosAsync(CancellationToken cancellationToken = default)
    {
        var creditosData = await _context.Creditos
            .Where(c => c.CreditoActivo)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Credito>>(creditosData);
    }

    public async Task AddAsync(Credito credito, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credito, nameof(credito));

        var creditoData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Credito>(credito);
        _context.Creditos.Add(creditoData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Credito credito, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(credito, nameof(credito));

        var creditoData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Credito>(credito);
        _context.Creditos.Update(creditoData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var creditoData = await _context.Creditos.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (creditoData is null)
            return;

        _context.Creditos.Remove(creditoData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
