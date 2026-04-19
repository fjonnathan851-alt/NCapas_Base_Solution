namespace Data_Access.Repositories;

/// <summary>
/// Interfaz genérica base para repositorios.
/// Define los métodos básicos de acceso a datos.
/// </summary>
/// <typeparam name="TEntity">Tipo de entidad de dominio.</typeparam>
public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
