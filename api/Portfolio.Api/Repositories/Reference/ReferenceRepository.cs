using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Portfolio.Api.Models;
using Portfolio.Api.Services;
using Portfolio.Api.Types;

namespace Portfolio.Api.Repositories;

public sealed class ReferenceRepository(Database context, IMemoryCache cache, CacheInvalidator cacheInvalidator)
    : BaseRepository(cache), IReferenceRepository
{
    private const string VisibleCacheKey = "references:visible";
    private const string AllCacheKey = "references:all";

    public Task<IReadOnlyList<Reference>> GetVisibleAsync(CancellationToken cancellationToken = default) =>
        GetOrderedAsync(VisibleCacheKey, onlyVisible: true, cancellationToken);

    public Task<IReadOnlyList<Reference>> GetAllAsync(CancellationToken cancellationToken = default) =>
        GetOrderedAsync(AllCacheKey, onlyVisible: false, cancellationToken);

    public async Task<Reference?> GetAsync(ReferenceId id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"reference:{id}";
        if (TryGetCache(cacheKey, out Reference? cached)) return cached;

        var reference = await context.Reference.AsNoTracking().SingleOrDefaultAsync(r => r.Id == id, cancellationToken);
        SetCache(cacheKey, reference, cacheInvalidator.GetReferencesChangeToken());
        return reference;
    }

    public async Task<Reference?> GetTrackedAsync(ReferenceId id, CancellationToken cancellationToken = default)
    {
        return await context.Reference.FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(Reference reference, CancellationToken cancellationToken = default)
    {
        context.Reference.Add(reference);
        await context.SaveChangesAsync(cancellationToken);
        cacheInvalidator.InvalidateReferences();
    }

    public async Task UpdateAsync(Reference reference, CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
        cacheInvalidator.InvalidateReferences();
    }

    public async Task DeleteAsync(Reference reference, CancellationToken cancellationToken = default)
    {
        context.Reference.Remove(reference);
        await context.SaveChangesAsync(cancellationToken);
        cacheInvalidator.InvalidateReferences();
    }

    private async Task<IReadOnlyList<Reference>> GetOrderedAsync(string cacheKey, bool onlyVisible, CancellationToken cancellationToken)
    {
        if (TryGetCache(cacheKey, out IReadOnlyList<Reference>? cached) && cached is not null) return cached;

        var references = context.Reference.AsNoTracking();
        if (onlyVisible) references = references.Where(r => r.IsVisible);

        var result = await references
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.Name)
            .ToListAsync(cancellationToken);
        SetCache(cacheKey, result, cacheInvalidator.GetReferencesChangeToken());
        return result;
    }
}
