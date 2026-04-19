using AutoMapper;
using Data_Access.Context;
using Domain_Layer.Cooperativa.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Interfaz de repositorio para la entidad Empleado.
/// </summary>
public interface IEmpleadoRepository
{
    Task<Empleado?> GetByIdAsync(long personaId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Empleado>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Empleado>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default);
    Task AddAsync(Empleado empleado, CancellationToken cancellationToken = default);
    Task UpdateAsync(Empleado empleado, CancellationToken cancellationToken = default);
    Task DeleteAsync(long personaId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementación del repositorio de Empleado.
/// </summary>
public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly CooperativaDatabaseContext _context;
    private readonly IMapper _mapper;

    public EmpleadoRepository(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        _context = context;
        _mapper = mapper;
    }

    public async Task<Empleado?> GetByIdAsync(long personaId, CancellationToken cancellationToken = default)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));

        var empleadoData = await _context.Empleados
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.PersonaId == personaId, cancellationToken);

        return empleadoData is null ? null : _mapper.Map<Empleado>(empleadoData);
    }

    public async Task<IEnumerable<Empleado>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var empleadosData = await _context.Empleados
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Empleado>>(empleadosData);
    }

    public async Task<IEnumerable<Empleado>> GetByAgenciaIdAsync(int agenciaId, CancellationToken cancellationToken = default)
    {
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));

        var empleadosData = await _context.Empleados
            .Where(e => e.AgenciaId == agenciaId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<IEnumerable<Empleado>>(empleadosData);
    }

    public async Task AddAsync(Empleado empleado, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(empleado, nameof(empleado));

        var empleadoData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Empleado>(empleado);
        _context.Empleados.Add(empleadoData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Empleado empleado, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(empleado, nameof(empleado));

        var empleadoData = _mapper.Map<Data_Access_Layer.Entities.Cooperativa.Empleado>(empleado);
        _context.Empleados.Update(empleadoData);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long personaId, CancellationToken cancellationToken = default)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));

        var empleadoData = await _context.Empleados.FindAsync(new object[] { personaId }, cancellationToken: cancellationToken);
        if (empleadoData is null)
            return;

        _context.Empleados.Remove(empleadoData);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
