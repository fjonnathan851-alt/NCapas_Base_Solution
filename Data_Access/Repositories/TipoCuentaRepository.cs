using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad TipoCuenta.
/// </summary>
public interface ITipoCuentaRepository
{
    Task<TipoCuenta?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TipoCuenta>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(TipoCuenta tipoCuenta, CancellationToken cancellationToken = default);
    Task UpdateAsync(TipoCuenta tipoCuenta, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de TipoCuenta.
/// </summary>
public class TipoCuentaRepository : ITipoCuentaRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public TipoCuentaRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<TipoCuenta?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El Id no puede estar vacío", nameof(id));

        var tipoCuentaData = await _context.TipoCuenta
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TipoCuentaId == id, cancellationToken);

        return tipoCuentaData is null ? null : _mapper.Map<TipoCuenta>(tipoCuentaData);
    }

    public async Task<IEnumerable<TipoCuenta>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tiposCuentaData = await _context.TipoCuenta
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<TipoCuenta>>(tiposCuentaData);
    }

    public async Task AddAsync(TipoCuenta tipoCuenta, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tipoCuenta, nameof(tipoCuenta));

        var tipoCuentaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.TipoCuentum>(tipoCuenta);
        _context.TipoCuenta.Add(tipoCuentaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TipoCuenta tipoCuenta, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tipoCuenta, nameof(tipoCuenta));

        var tipoCuentaData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.TipoCuentum>(tipoCuenta);
        _context.TipoCuenta.Update(tipoCuentaData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El Id no puede estar vacío", nameof(id));

        var tipoCuentaData = await _context.TipoCuenta.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (tipoCuentaData is null)
            return;

        _context.TipoCuenta.Remove(tipoCuentaData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
