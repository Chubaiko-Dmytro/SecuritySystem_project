using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SecuritySystem.Core;

public class SecurityUnitRepository : IRepository<SecurityUnit>
{
    private readonly List<SecurityUnit> _units = new();

    public Task AddAsync(SecurityUnit entity, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (entity != null && !_units.Any(u => u.Id == entity.Id))
            _units.Add(entity);
        return Task.CompletedTask;
    }

    public Task<bool> RemoveAsync(int id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var item = _units.FirstOrDefault(u => u.Id == id);
        if (item is null) return Task.FromResult(false);
        return Task.FromResult(_units.Remove(item));
    }

    public Task<IEnumerable<SecurityUnit>> GetAllAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult<IEnumerable<SecurityUnit>>(_units.ToList());
    }

    public Task<SecurityUnit?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(_units.FirstOrDefault(u => u.Id == id));
    }

    public Task<bool> UpdateAsync(SecurityUnit entity, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (entity is null) return Task.FromResult(false);
        int index = _units.FindIndex(u => u.Id == entity.Id);
        if (index == -1) return Task.FromResult(false);
        _units[index] = entity;
        return Task.FromResult(true);
    }
}
