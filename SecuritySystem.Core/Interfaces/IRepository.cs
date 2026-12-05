using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SecuritySystem.Core;

public interface IRepository<T> where T : IEntity
{
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    Task<bool> UpdateAsync(T entity, CancellationToken ct = default);
    Task<bool> RemoveAsync(int id, CancellationToken ct = default);
}
