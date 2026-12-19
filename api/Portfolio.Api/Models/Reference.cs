using System.ComponentModel.DataAnnotations;
using Portfolio.Api.Types;

namespace Portfolio.Api.Models;

public sealed class Reference
{
    [Required] public ReferenceId Id { get; set; } = ReferenceId.New();

    [Required] public string Name { get; set; } = null!;

    [Required] public string Role { get; set; } = null!;

    [Required] public string Organisation { get; set; } = null!;

    public string? Relationship { get; set; }

    [Required] public string Quote { get; set; } = null!;

    public string? LinkedInUrl { get; set; }

    [Required] public int DisplayOrder { get; set; }

    [Required] public bool IsVisible { get; set; } = true;
}
