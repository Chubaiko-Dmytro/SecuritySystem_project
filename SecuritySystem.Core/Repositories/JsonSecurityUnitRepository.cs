using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SecuritySystem.Core;

public class JsonSecurityUnitRepository : IRepository<SecurityUnit>
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public JsonSecurityUnitRepository(string filePath = "data/units.json")
    {
        _filePath = filePath;
    }

    private async Task<List<SecurityUnit>> LoadAsync(CancellationToken ct)
    {
        if (!File.Exists(_filePath))
            return new List<SecurityUnit>();

        try
        {
            await using var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
            return await JsonSerializer.DeserializeAsync<List<SecurityUnit>>(fs, JsonOptions, ct) ?? new();
        }
        catch
        {
            return new List<SecurityUnit>();
        }
    }

    private async Task SaveAsync(List<SecurityUnit> units, CancellationToken ct)
    {
        string? dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        await using var fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
        await JsonSerializer.SerializeAsync(fs, units, JsonOptions, ct);
    }

    public async Task AddAsync(SecurityUnit entity, CancellationToken ct = default)
    {
        var list = await LoadAsync(ct);
        if (!list.Any(u => u.Id == entity.Id))
        {
            list.Add(entity);
            await SaveAsync(list, ct);
        }
    }

    public async Task<bool> RemoveAsync(int id, CancellationToken ct = default)
    {
        var list = await LoadAsync(ct);
        var item = list.FirstOrDefault(u => u.Id == id);
        if (item == null) return false;
        list.Remove(item);
        await SaveAsync(list, ct);
        return true;
    }

    public async Task<IEnumerable<SecurityUnit>> GetAllAsync(CancellationToken ct = default) =>
        await LoadAsync(ct);

    public async Task<SecurityUnit?> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await LoadAsync(ct)).FirstOrDefault(u => u.Id == id);

    public async Task<bool> UpdateAsync(SecurityUnit entity, CancellationToken ct = default)
    {
        var list = await LoadAsync(ct);
        int idx = list.FindIndex(u => u.Id == entity.Id);
        if (idx == -1) return false;
        list[idx] = entity;
        await SaveAsync(list, ct);
        return true;
    }
}
