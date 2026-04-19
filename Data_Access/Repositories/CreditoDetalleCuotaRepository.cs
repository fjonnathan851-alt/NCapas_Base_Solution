using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad CreditoDetalleCuota.
/// </summary>
public interface ICreditoDetalleCuotaRepository
{
    Task<CreditoDetalleCuota?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IEnumerable<CreditoDetalleCuota>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<CreditoDetalleCuota>> GetByCreditoIdAsync(long creditoId, CancellationToken cancellationToken = default);
    Task<IEnumerable<CreditoDetalleCuota>> GetPendientesByCreditoIdAsync(long creditoId, CancellationToken cancellationToken = default);
    Task AddAsync(CreditoDetalleCuota creditoDetalleCuota, CancellationToken cancellationToken = default);
    Task UpdateAsync(CreditoDetalleCuota creditoDetalleCuota, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de CreditoDetalleCuota.
/// </summary>
public class CreditoDetalleCuotaRepository : ICreditoDetalleCuotaRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public CreditoDetalleCuotaRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<CreditoDetalleCuota?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var creditoDetalleCuotaData = await _context.CreditoDetalleCuota
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CredDetId == id, cancellationToken);

        return creditoDetalleCuotaData is null ? null : _mapper.Map<CreditoDetalleCuota>(creditoDetalleCuotaData);
    }

    public async Task<IEnumerable<CreditoDetalleCuota>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var creditoDetalleCuotasData = await _context.CreditoDetalleCuota
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<CreditoDetalleCuota>>(creditoDetalleCuotasData);
    }

    public async Task<IEnumerable<CreditoDetalleCuota>> GetByCreditoIdAsync(long creditoId, CancellationToken cancellationToken = default)
    {
        if (creditoId <= 0)
            throw new ArgumentException("El CreditoId debe ser mayor a 0", nameof(creditoId));

        var creditoDetalleCuotasData = await _context.CreditoDetalleCuota
            .Where(c => c.CreditoId == creditoId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<CreditoDetalleCuota>>(creditoDetalleCuotasData);
    }

    public async Task<IEnumerable<CreditoDetalleCuota>> GetPendientesByCreditoIdAsync(long creditoId, CancellationToken cancellationToken = default)
    {
        if (creditoId <= 0)
            throw new ArgumentException("El CreditoId debe ser mayor a 0", nameof(creditoId));

        var creditoDetalleCuotasData = await _context.CreditoDetalleCuota
            .Where(c => c.CreditoId == creditoId && c.CredDetIdCapPend > 0)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<CreditoDetalleCuota>>(creditoDetalleCuotasData);
    }

    public async Task AddAsync(CreditoDetalleCuota creditoDetalleCuota, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(creditoDetalleCuota, nameof(creditoDetalleCuota));

        var creditoDetalleCuotaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.CreditoDetalleCuotum>(creditoDetalleCuota);
        _context.CreditoDetalleCuota.Add(creditoDetalleCuotaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(CreditoDetalleCuota creditoDetalleCuota, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(creditoDetalleCuota, nameof(creditoDetalleCuota));

        var creditoDetalleCuotaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.CreditoDetalleCuotum>(creditoDetalleCuota);
        _context.CreditoDetalleCuota.Update(creditoDetalleCuotaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var creditoDetalleCuotaData = await _context.CreditoDetalleCuota.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (creditoDetalleCuotaData is null)
            return;

        _context.CreditoDetalleCuota.Remove(creditoDetalleCuotaData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
