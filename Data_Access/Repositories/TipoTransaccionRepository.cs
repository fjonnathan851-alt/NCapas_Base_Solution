using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad TipoTransaccion.
/// </summary>
public interface ITipoTransaccionRepository
{
    Task<TipoTransaccion?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoTransaccion>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(TipoTransaccion tipoTransaccion, CancellationToken cancellationToken = default);
    Task UpdateAsync(TipoTransaccion tipoTransaccion, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de TipoTransaccion.
/// </summary>
public class TipoTransaccionRepository : ITipoTransaccionRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public TipoTransaccionRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<TipoTransaccion?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El Id no puede estar vacío", nameof(id));

        var tipoTransaccionData = await _context.TipoTransaccions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TipoTransId == id, cancellationToken);

        return tipoTransaccionData is null ? null : _mapper.Map<TipoTransaccion>(tipoTransaccionData);
    }

    public async Task<IEnumerable<TipoTransaccion>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tiposTransaccionData = await _context.TipoTransaccions
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<TipoTransaccion>>(tiposTransaccionData);
    }

    public async Task AddAsync(TipoTransaccion tipoTransaccion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tipoTransaccion, nameof(tipoTransaccion));

        var tipoTransaccionData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.TipoTransaccion>(tipoTransaccion);
        _context.TipoTransaccions.Add(tipoTransaccionData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TipoTransaccion tipoTransaccion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tipoTransaccion, nameof(tipoTransaccion));

        var tipoTransaccionData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.TipoTransaccion>(tipoTransaccion);
        _context.TipoTransaccions.Update(tipoTransaccionData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El Id no puede estar vacío", nameof(id));

        var tipoTransaccionData = await _context.TipoTransaccions.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (tipoTransaccionData is null)
            return;

        _context.TipoTransaccions.Remove(tipoTransaccionData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
