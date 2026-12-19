using Portfolio.Api.Models;
using Portfolio.Api.Types;

namespace Portfolio.Api.Repositories;

public interface IReferenceRepository
{
    Task<IReadOnlyList<Reference>> GetVisibleAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Reference>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Reference?> GetAsync(ReferenceId id, CancellationToken cancellationToken = default);
    Task<Reference?> GetTrackedAsync(ReferenceId id, CancellationToken cancellationToken = default);
    Task AddAsync(Reference reference, CancellationToken cancellationToken = default);
    Task UpdateAsync(Reference reference, CancellationToken cancellationToken = default);
    Task DeleteAsync(Reference reference, CancellationToken cancellationToken = default);
}
