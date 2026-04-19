using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad Cliente.
/// </summary>
public interface IClienteRepository
{
    Task<Cliente?> GetByIdAsync(long personaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Cliente>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Cliente>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default);
    Task AddAsync(Cliente cliente, CancellationToken cancellationToken = default);
    Task UpdateAsync(Cliente cliente, CancellationToken cancellationToken = default);
    Task DeleteAsync(long personaId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de Cliente.
/// </summary>
public class ClienteRepository : IClienteRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public ClienteRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<Cliente?> GetByIdAsync(long personaId, CancellationToken cancellationToken = default)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));

        var clienteData = await _context.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.PersonaId == personaId, cancellationToken);

        return clienteData is null ? null : _mapper.Map<Cliente>(clienteData);
    }

    public async Task<IEnumerable<Cliente>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var clientesData = await _context.Clientes
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Cliente>>(clientesData);
    }

    public async Task<IEnumerable<Cliente>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default)
    {
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));

        var clientesData = await _context.Clientes
            .Where(c => c.AgenciaId == agenciaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Cliente>>(clientesData);
    }

    public async Task AddAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cliente, nameof(cliente));

        var clienteData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Cliente>(cliente);
        _context.Clientes.Add(clienteData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cliente, nameof(cliente));

        var clienteData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Cliente>(cliente);
        _context.Clientes.Update(clienteData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long personaId, CancellationToken cancellationToken = default)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));

        var clienteData = await _context.Clientes.FindAsync(new object[] { personaId }, cancellationToken: cancellationToken);
        if (clienteData is null)
            return;

        _context.Clientes.Remove(clienteData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
