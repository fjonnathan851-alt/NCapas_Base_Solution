using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad TipoCredito.
/// </summary>
public interface ITipoCreditoRepository
{
    Task<TipoCredito?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoCredito>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(TipoCredito tipoCredito, CancellationToken cancellationToken = default);
    Task UpdateAsync(TipoCredito tipoCredito, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de TipoCredito.
/// </summary>
public class TipoCreditoRepository : ITipoCreditoRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public TipoCreditoRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<TipoCredito?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El Id no puede estar vacío", nameof(id));

        var tipoCreditoData = await _context.TipoCreditos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TipoCredId == id, cancellationToken);

        return tipoCreditoData is null ? null : _mapper.Map<TipoCredito>(tipoCreditoData);
    }

    public async Task<IEnumerable<TipoCredito>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tiposCreditoData = await _context.TipoCreditos
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<TipoCredito>>(tiposCreditoData);
    }

    public async Task AddAsync(TipoCredito tipoCredito, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tipoCredito, nameof(tipoCredito));

        var tipoCreditoData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.TipoCredito>(tipoCredito);
        _context.TipoCreditos.Add(tipoCreditoData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TipoCredito tipoCredito, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tipoCredito, nameof(tipoCredito));

        var tipoCreditoData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.TipoCredito>(tipoCredito);
        _context.TipoCreditos.Update(tipoCreditoData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El Id no puede estar vacío", nameof(id));

        var tipoCreditoData = await _context.TipoCreditos.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (tipoCreditoData is null)
            return;

        _context.TipoCreditos.Remove(tipoCreditoData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
