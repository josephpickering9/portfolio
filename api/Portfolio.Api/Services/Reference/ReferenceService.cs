using Portfolio.Api.Extensions;
using Portfolio.Api.Models;
using Portfolio.Api.Repositories;
using Portfolio.Api.Requests;
using Portfolio.Api.Types;

namespace Portfolio.Api.Services;

public sealed class ReferenceService(IReferenceRepository repository, ILogger<ReferenceService> logger) : IReferenceService
{
    public async Task<Result<IReadOnlyList<Reference>>> GetVisibleReferencesAsync(CancellationToken cancellationToken = default) =>
        (await repository.GetVisibleAsync(cancellationToken)).ToOk();

    public async Task<Result<IReadOnlyList<Reference>>> GetAllReferencesAsync(CancellationToken cancellationToken = default) =>
        (await repository.GetAllAsync(cancellationToken)).ToOk();

    public async Task<Result<Reference>> GetReferenceAsync(ReferenceId id, CancellationToken cancellationToken = default) =>
        (await repository.GetAsync(id, cancellationToken)).ToResultOrFail(ErrorCodes.ReferenceNotFound);

    public async Task<Result<Reference>> CreateReferenceAsync(CreateReference createReference, CancellationToken cancellationToken = default)
    {
        var reference = new Reference();
        ApplyDetails(reference, createReference);

        await repository.AddAsync(reference, cancellationToken);

        return reference.ToOk();
    }

    public async Task<Result<Reference>> UpdateReferenceAsync(ReferenceId id, CreateReference updateReference, CancellationToken cancellationToken = default)
    {
        var reference = await repository.GetTrackedAsync(id, cancellationToken);
        if (reference is null)
        {
            logger.LogWarning("Reference {ReferenceId} not found for update.", id);
            return ErrorCodes.ReferenceNotFound.ToFail();
        }

        ApplyDetails(reference, updateReference);

        await repository.UpdateAsync(reference, cancellationToken);

        return reference.ToOk();
    }

    public async Task<Result> DeleteReferenceAsync(ReferenceId id, CancellationToken cancellationToken = default)
    {
        var reference = await repository.GetTrackedAsync(id, cancellationToken);
        if (reference is null)
        {
            logger.LogWarning("Reference {ReferenceId} not found for deletion.", id);
            return ErrorCodes.ReferenceNotFound.ToFail();
        }

        await repository.DeleteAsync(reference, cancellationToken);

        return Result.Ok();
    }

    private static void ApplyDetails(Reference reference, CreateReference request)
    {
        reference.Name = request.Name;
        reference.Role = request.Role;
        reference.Organisation = request.Organisation;
        reference.Relationship = request.Relationship;
        reference.Quote = request.Quote;
        reference.LinkedInUrl = request.LinkedInUrl;
        reference.DisplayOrder = request.DisplayOrder;
        reference.IsVisible = request.IsVisible;
    }
}
