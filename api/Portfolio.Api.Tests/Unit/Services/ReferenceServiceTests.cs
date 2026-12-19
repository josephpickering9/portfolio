using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Portfolio.Api.Models;
using Portfolio.Api.Repositories;
using Portfolio.Api.Requests;
using Portfolio.Api.Services;
using Portfolio.Api.Types;
using Xunit;

namespace Portfolio.Api.Tests.Unit.Services;

public class ReferenceServiceTests : BaseServiceTests
{
    private readonly ReferenceService _referenceService;

    public ReferenceServiceTests()
    {
        var repository = new ReferenceRepository(Context, new MemoryCache(new MemoryCacheOptions()), new CacheInvalidator());
        _referenceService = new ReferenceService(repository, NullLogger<ReferenceService>.Instance);
    }

    [Fact]
    public async Task GetVisibleReferencesAsync_NoReferences_ReturnsEmptyList()
    {
        var result = (await _referenceService.GetVisibleReferencesAsync()).ExpectSuccess();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetVisibleReferencesAsync_HidesHiddenAndOrdersByDisplayOrderThenName()
    {
        await _referenceService.CreateReferenceAsync(NewReference("Zoe", displayOrder: 1));
        await _referenceService.CreateReferenceAsync(NewReference("Adam", displayOrder: 1));
        await _referenceService.CreateReferenceAsync(NewReference("Hidden", displayOrder: 0, isVisible: false));
        await _referenceService.CreateReferenceAsync(NewReference("First", displayOrder: 0));

        var result = (await _referenceService.GetVisibleReferencesAsync()).ExpectSuccess();

        Assert.Equal(["First", "Adam", "Zoe"], result.Select(r => r.Name));
    }

    [Fact]
    public async Task GetAllReferencesAsync_IncludesHiddenReferences()
    {
        await _referenceService.CreateReferenceAsync(NewReference("Visible"));
        await _referenceService.CreateReferenceAsync(NewReference("Hidden", isVisible: false));

        var result = (await _referenceService.GetAllReferencesAsync()).ExpectSuccess();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetReferenceAsync_InvalidId_ReturnsNotFoundFailure()
    {
        var error = (await _referenceService.GetReferenceAsync(ReferenceId.New())).ExpectFailure();

        Assert.Equal(ErrorCodes.ReferenceNotFound, error);
    }

    [Fact]
    public async Task CreateReferenceAsync_NewReference_PersistsAndIsReadable()
    {
        var created = (await _referenceService.CreateReferenceAsync(NewReference("Jane Doe"))).ExpectSuccess();

        var fetched = (await _referenceService.GetReferenceAsync(created.Id)).ExpectSuccess();

        Assert.Equal("Jane Doe", fetched.Name);
        Assert.Equal("Engineering Manager", fetched.Role);
        Assert.True(fetched.IsVisible);
    }

    [Fact]
    public async Task UpdateReferenceAsync_ValidId_UpdatesAndInvalidatesCache()
    {
        var created = (await _referenceService.CreateReferenceAsync(NewReference("Before"))).ExpectSuccess();
        (await _referenceService.GetVisibleReferencesAsync()).ExpectSuccess();

        var updated = (await _referenceService.UpdateReferenceAsync(created.Id, NewReference("After", isVisible: false))).ExpectSuccess();

        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("After", updated.Name);
        Assert.Empty((await _referenceService.GetVisibleReferencesAsync()).ExpectSuccess());
    }

    [Fact]
    public async Task UpdateReferenceAsync_InvalidId_ReturnsNotFoundFailure()
    {
        var error = (await _referenceService.UpdateReferenceAsync(ReferenceId.New(), NewReference("Nobody"))).ExpectFailure();

        Assert.Equal(ErrorCodes.ReferenceNotFound, error);
    }

    [Fact]
    public async Task DeleteReferenceAsync_ValidId_RemovesReference()
    {
        var created = (await _referenceService.CreateReferenceAsync(NewReference("Gone"))).ExpectSuccess();

        Assert.True((await _referenceService.DeleteReferenceAsync(created.Id)).IsSuccess);

        var error = (await _referenceService.GetReferenceAsync(created.Id)).ExpectFailure();
        Assert.Equal(ErrorCodes.ReferenceNotFound, error);
    }

    [Fact]
    public async Task DeleteReferenceAsync_InvalidId_ReturnsNotFoundFailure()
    {
        var error = (await _referenceService.DeleteReferenceAsync(ReferenceId.New())).Error;

        Assert.Equal(ErrorCodes.ReferenceNotFound, error);
    }

    private static CreateReference NewReference(string name, int displayOrder = 0, bool isVisible = true) =>
        new()
        {
            Name = name,
            Role = "Engineering Manager",
            Organisation = "Acme",
            Relationship = "Line manager",
            Quote = "A reliable engineer.",
            LinkedInUrl = "https://www.linkedin.com/in/example",
            DisplayOrder = displayOrder,
            IsVisible = isVisible
        };
}
