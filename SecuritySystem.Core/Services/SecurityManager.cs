using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace SecuritySystem.Core;

public class SecurityManager
{
    private readonly IRepository<SecurityUnit> _repository;
    private readonly ILogger<SecurityManager> _logger;

    public SecurityManager(IRepository<SecurityUnit> repository, ILogger<SecurityManager> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<SecurityUnit>> GetAllAsync(CancellationToken ct = default) =>
        await _repository.GetAllAsync(ct);

    public async Task AddAsync(SecurityUnit unit, CancellationToken ct = default)
    {
        await _repository.AddAsync(unit, ct);
        _logger.LogInformation("Успішно додано юніт: [{Type}] ID:{Id} '{Name}'", unit.UnitType, unit.Id, unit.Name);
    }

    public async Task<bool> UpdateAsync(SecurityUnit unit, CancellationToken ct = default)
    {
        bool result = await _repository.UpdateAsync(unit, ct);
        if (result)
            _logger.LogInformation("Оновлено юніт ID:{Id} '{Name}'", unit.Id, unit.Name);
        return result;
    }

    public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
    {
        bool result = await _repository.RemoveAsync(id, ct);
        if (result)
            _logger.LogInformation("Видалено юніт ID:{Id}", id);
        return result;
    }

    // LINQ фільтрація за назвою
    public async Task<IEnumerable<SecurityUnit>> FilterByNameAsync(string query, CancellationToken ct = default)
    {
        var all = await _repository.GetAllAsync(ct);
        if (string.IsNullOrWhiteSpace(query))
            return all.OrderBy(u => u.Id);

        return all
            .Where(u => u.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(u => u.Id);
    }

    // Симуляція реакцій на загрозу
    public async Task<IEnumerable<(SecurityUnit Unit, AlertResult Result)>> EvaluateThreatAsync(
        ThreatContext context, CancellationToken ct = default)
    {
        var all = await _repository.GetAllAsync(ct);
        _logger.LogInformation("Запуск симуляції датчика: {Level}, {Time}, {Vis}м", context.Level, context.Time, context.VisibilityMeters);

        return all.Select(unit => (Unit: unit, Result: unit.ProcessThreat(context)));
    }
}
