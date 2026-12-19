using System.Net;
using Portfolio.Api.Models;
using Portfolio.Api.Requests;
using Portfolio.Api.Tests.Fixtures;
using Portfolio.Api.Types;
using Xunit;

namespace Portfolio.Api.Tests.Integration;

public class ReferenceControllerIntegrationTests(CustomWebApplicationFactory customWebApplicationFactory)
    : BaseControllerIntegrationTests(customWebApplicationFactory), IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task GetReferences_NoReferences_ReturnsEmptyList()
    {
        var httpResponse = await Client.GetAsync("/reference");

        Assert.Equal(HttpStatusCode.OK, httpResponse.StatusCode);
        var response = GetJsonContent<List<Reference>>(await httpResponse.Content.ReadAsStringAsync());
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetReferences_ReturnsOnlyVisibleInDisplayOrder()
    {
        await CreateReferenceAsync("Second", displayOrder: 2);
        await CreateReferenceAsync("Hidden", displayOrder: 0, isVisible: false);
        await CreateReferenceAsync("First", displayOrder: 1);

        var httpResponse = await Client.GetAsync("/reference");

        Assert.Equal(HttpStatusCode.OK, httpResponse.StatusCode);
        var response = GetJsonContent<List<Reference>>(await httpResponse.Content.ReadAsStringAsync());
        Assert.NotNull(response);
        Assert.Equal(["First", "Second"], response.Select(r => r.Name));
    }

    [Fact]
    public async Task GetAllReferences_Authorized_IncludesHiddenReferences()
    {
        await CreateReferenceAsync("Visible");
        await CreateReferenceAsync("Hidden", isVisible: false);

        var httpResponse = await AuthenticatedClient.GetAsync("/reference/all");

        Assert.Equal(HttpStatusCode.OK, httpResponse.StatusCode);
        var response = GetJsonContent<List<Reference>>(await httpResponse.Content.ReadAsStringAsync());
        Assert.NotNull(response);
        Assert.Equal(2, response.Count);
    }

    [Fact]
    public async Task GetAllReferences_Unauthorized_ReturnsUnauthorized()
    {
        var httpResponse = await Client.GetAsync("/reference/all");

        await AssertErrorAsync(httpResponse, HttpStatusCode.Unauthorized, ErrorCodes.Unauthorized);
    }

    [Fact]
    public async Task GetReference_ExistingId_ReturnsReference()
    {
        var reference = await CreateReferenceAsync("Existing", isVisible: false);

        var httpResponse = await AuthenticatedClient.GetAsync($"/reference/{reference.Id}");

        Assert.Equal(HttpStatusCode.OK, httpResponse.StatusCode);
        var response = GetJsonContent<Reference>(await httpResponse.Content.ReadAsStringAsync());
        Assert.NotNull(response);
        Assert.Equal(reference.Id, response.Id);
    }

    [Fact]
    public async Task GetReference_NonExistingId_ReturnsNotFound()
    {
        var httpResponse = await AuthenticatedClient.GetAsync($"/reference/{ReferenceId.New()}");

        await AssertErrorAsync(httpResponse, HttpStatusCode.NotFound, ErrorCodes.ReferenceNotFound);
    }

    [Fact]
    public async Task PostReference_Authorized_CreatesReference()
    {
        var httpResponse = await AuthenticatedClient.PostAsync("/reference", CreateJsonContent(NewRequest()));

        Assert.Equal(HttpStatusCode.Created, httpResponse.StatusCode);
        var created = GetJsonContent<Reference>(await httpResponse.Content.ReadAsStringAsync());
        Assert.NotNull(created);
        Assert.EndsWith($"/reference/{created.Id}", httpResponse.Headers.Location?.ToString());
        Assert.Equal("Jane Doe", created.Name);
        Assert.True(created.IsVisible);
    }

    [Fact]
    public async Task PostReference_Unauthorized_ReturnsUnauthorized()
    {
        var httpResponse = await Client.PostAsync("/reference", CreateJsonContent(NewRequest()));

        await AssertErrorAsync(httpResponse, HttpStatusCode.Unauthorized, ErrorCodes.Unauthorized);
    }

    [Fact]
    public async Task PostReference_MissingQuote_ReturnsValidationCode()
    {
        var httpResponse = await AuthenticatedClient.PostAsync("/reference", CreateJsonContent(NewRequest() with { Quote = "" }));

        await AssertErrorAsync(httpResponse, HttpStatusCode.BadRequest, ErrorCodes.QuoteRequired);
    }

    [Fact]
    public async Task PostReference_NonHttpsLinkedInUrl_ReturnsValidationCode()
    {
        var request = NewRequest() with { LinkedInUrl = "javascript:alert(1)" };

        var httpResponse = await AuthenticatedClient.PostAsync("/reference", CreateJsonContent(request));

        await AssertErrorAsync(httpResponse, HttpStatusCode.BadRequest, ErrorCodes.LinkedInUrlInvalid);
    }

    [Fact]
    public async Task PutReference_ExistingId_UpdatesAndPublicListReflectsIt()
    {
        var reference = await CreateReferenceAsync("Before");
        Assert.Single(GetJsonContent<List<Reference>>(await (await Client.GetAsync("/reference")).Content.ReadAsStringAsync())!);

        var httpResponse = await AuthenticatedClient.PutAsync($"/reference/{reference.Id}", CreateJsonContent(NewRequest() with { IsVisible = false }));

        Assert.Equal(HttpStatusCode.OK, httpResponse.StatusCode);
        var publicList = GetJsonContent<List<Reference>>(await (await Client.GetAsync("/reference")).Content.ReadAsStringAsync());
        Assert.NotNull(publicList);
        Assert.Empty(publicList);
    }

    [Fact]
    public async Task PutReference_NonExistingId_ReturnsNotFound()
    {
        var httpResponse = await AuthenticatedClient.PutAsync($"/reference/{ReferenceId.New()}", CreateJsonContent(NewRequest()));

        await AssertErrorAsync(httpResponse, HttpStatusCode.NotFound, ErrorCodes.ReferenceNotFound);
    }

    [Fact]
    public async Task DeleteReference_ExistingId_ReturnsNoContent()
    {
        var reference = await CreateReferenceAsync();

        var httpResponse = await AuthenticatedClient.DeleteAsync($"/reference/{reference.Id}");

        Assert.Equal(HttpStatusCode.NoContent, httpResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteReference_NonExistingId_ReturnsNotFound()
    {
        var httpResponse = await AuthenticatedClient.DeleteAsync($"/reference/{ReferenceId.New()}");

        await AssertErrorAsync(httpResponse, HttpStatusCode.NotFound, ErrorCodes.ReferenceNotFound);
    }

    private static CreateReference NewRequest() =>
        new()
        {
            Name = "Jane Doe",
            Role = "Engineering Manager",
            Organisation = "Acme",
            Relationship = "Line manager",
            Quote = "A reliable engineer.",
            LinkedInUrl = "https://www.linkedin.com/in/jane-doe",
            DisplayOrder = 0,
            IsVisible = true
        };
}
