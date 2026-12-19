using Portfolio.Api.Models;
using Portfolio.Api.Requests;
using Portfolio.Api.Types;

namespace Portfolio.Api.Services;

public interface IReferenceService
{
    Task<Result<IReadOnlyList<Reference>>> GetVisibleReferencesAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Reference>>> GetAllReferencesAsync(CancellationToken cancellationToken = default);
    Task<Result<Reference>> GetReferenceAsync(ReferenceId id, CancellationToken cancellationToken = default);
    Task<Result<Reference>> CreateReferenceAsync(CreateReference createReference, CancellationToken cancellationToken = default);
    Task<Result<Reference>> UpdateReferenceAsync(ReferenceId id, CreateReference updateReference, CancellationToken cancellationToken = default);
    Task<Result> DeleteReferenceAsync(ReferenceId id, CancellationToken cancellationToken = default);
}
