using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Extensions;
using Portfolio.Api.Models;
using Portfolio.Api.Requests;
using Portfolio.Api.Services;
using Portfolio.Api.Types;

namespace Portfolio.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class ReferenceController(IReferenceService referenceService) : ControllerBase
{
    [HttpGet]
    public Task<ActionResult<IReadOnlyList<Reference>>> GetReferences(CancellationToken cancellationToken) =>
        referenceService.GetVisibleReferencesAsync(cancellationToken).ToResponse();

    [HttpGet("all")]
    [Authorize]
    public Task<ActionResult<IReadOnlyList<Reference>>> GetAllReferences(CancellationToken cancellationToken) =>
        referenceService.GetAllReferencesAsync(cancellationToken).ToResponse();

    [HttpGet("{id:guid}")]
    [Authorize]
    public Task<ActionResult<Reference>> GetReferenceById(ReferenceId id, CancellationToken cancellationToken) =>
        referenceService.GetReferenceAsync(id, cancellationToken).ToResponse();

    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public Task<ActionResult<Reference>> PostReference([FromBody] CreateReference createReference, CancellationToken cancellationToken) =>
        referenceService.CreateReferenceAsync(createReference, cancellationToken)
            .ToCreatedResponse(nameof(GetReferenceById), reference => new { id = reference.Id });

    [HttpPut("{id:guid}")]
    [Authorize]
    public Task<ActionResult<Reference>> PutReference(ReferenceId id, [FromBody] CreateReference updateReference, CancellationToken cancellationToken) =>
        referenceService.UpdateReferenceAsync(id, updateReference, cancellationToken).ToResponse();

    [HttpDelete("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> DeleteReference(ReferenceId id, CancellationToken cancellationToken) =>
        referenceService.DeleteReferenceAsync(id, cancellationToken).ToNoContentOrError();
}
