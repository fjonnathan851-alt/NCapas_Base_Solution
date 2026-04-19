using AutoMapper;
using Data_Access.Context;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Repositories;

/// <summary>
/// Clase base abstracta para repositorios.
/// Implementa las operaciones CRUD comunes.
/// </summary>
/// <typeparam name="TDomainEntity">Tipo de entidad de dominio.</typeparam>
/// <typeparam name="TDataEntity">Tipo de entidad de datos (EF).</typeparam>
public abstract class RepositoryBase<TDomainEntity, TDataEntity> : IRepository<TDomainEntity>
    where TDomainEntity : class
    where TDataEntity : class
{
    protected readonly CooperativaDatabaseContext Context;
    protected readonly IMapper Mapper;
    protected readonly DbSet<TDataEntity> DbSet;

    protected RepositoryBase(CooperativaDatabaseContext context, IMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(context, nameof(context));
        ArgumentNullException.ThrowIfNull(mapper, nameof(mapper));

        Context = context;
        Mapper = mapper;
        DbSet = context.Set<TDataEntity>();
    }

    public virtual async Task<TDomainEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var entity = await DbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (entity is null)
            return null;

        return Mapper.Map<TDomainEntity>(entity);
    }

    public virtual async Task<IEnumerable<TDomainEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await DbSet.ToListAsync(cancellationToken);
        return Mapper.Map<IEnumerable<TDomainEntity>>(entities);
    }

    public virtual async Task AddAsync(TDomainEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        var dataEntity = Mapper.Map<TDataEntity>(entity);
        DbSet.Add(dataEntity);
        await Context.SaveChangesAsync(cancellationToken);
    }

    public virtual async Task UpdateAsync(TDomainEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));

        var dataEntity = Mapper.Map<TDataEntity>(entity);
        DbSet.Update(dataEntity);
        await Context.SaveChangesAsync(cancellationToken);
    }

    public virtual async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));

        var entity = await DbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
        if (entity is not null)
        {
            DbSet.Remove(entity);
            await Context.SaveChangesAsync(cancellationToken);
        }
    }
}
