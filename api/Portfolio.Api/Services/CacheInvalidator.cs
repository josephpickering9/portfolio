using Microsoft.Extensions.Primitives;

namespace Portfolio.Api.Services;

public sealed class CacheInvalidator
{
    private CancellationTokenSource _projectsToken = new();
    private CancellationTokenSource _companiesToken = new();
    private CancellationTokenSource _tagsToken = new();
    private CancellationTokenSource _referencesToken = new();

    public IChangeToken GetProjectsChangeToken() =>
        new CancellationChangeToken(_projectsToken.Token);

    public IChangeToken GetCompaniesChangeToken() =>
        new CancellationChangeToken(_companiesToken.Token);

    public IChangeToken GetTagsChangeToken() =>
        new CancellationChangeToken(_tagsToken.Token);

    public IChangeToken GetReferencesChangeToken() =>
        new CancellationChangeToken(_referencesToken.Token);

    public void InvalidateProjects()
    {
        var cts = _projectsToken;
        _projectsToken = new CancellationTokenSource();
        cts.Cancel();
        cts.Dispose();
    }

    public void InvalidateCompanies()
    {
        var cts = _companiesToken;
        _companiesToken = new CancellationTokenSource();
        cts.Cancel();
        cts.Dispose();
    }

    public void InvalidateTags()
    {
        var cts = _tagsToken;
        _tagsToken = new CancellationTokenSource();
        cts.Cancel();
        cts.Dispose();
    }

    public void InvalidateReferences()
    {
        var cts = _referencesToken;
        _referencesToken = new CancellationTokenSource();
        cts.Cancel();
        cts.Dispose();
    }
}
