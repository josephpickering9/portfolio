namespace Portfolio.Api.Requests;

public sealed record CreateReference
{
    public required string Name { get; init; }
    public required string Role { get; init; }
    public required string Organisation { get; init; }
    public string? Relationship { get; init; }
    public required string Quote { get; init; }
    public string? LinkedInUrl { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsVisible { get; init; } = true;
}
