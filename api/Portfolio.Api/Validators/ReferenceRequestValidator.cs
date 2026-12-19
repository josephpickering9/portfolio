using FluentValidation;
using Portfolio.Api.Requests;
using Portfolio.Api.Types;

namespace Portfolio.Api.Validators;

public sealed class CreateReferenceValidator : AbstractValidator<CreateReference>
{
    private const int MaxNameLength = 200;
    private const int MaxRoleLength = 200;
    private const int MaxOrganisationLength = 200;
    private const int MaxRelationshipLength = 300;
    private const int MaxQuoteLength = 1500;
    private const int MaxLinkedInUrlLength = 500;

    public CreateReferenceValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ErrorCodes.NameRequired)
            .MaximumLength(MaxNameLength).WithMessage(ErrorCodes.NameTooLong);
        RuleFor(x => x.Role)
            .NotEmpty().WithMessage(ErrorCodes.RoleRequired)
            .MaximumLength(MaxRoleLength).WithMessage(ErrorCodes.RoleTooLong);
        RuleFor(x => x.Organisation)
            .NotEmpty().WithMessage(ErrorCodes.OrganisationRequired)
            .MaximumLength(MaxOrganisationLength).WithMessage(ErrorCodes.OrganisationTooLong);
        RuleFor(x => x.Relationship)
            .MaximumLength(MaxRelationshipLength).WithMessage(ErrorCodes.RelationshipTooLong)
            .When(x => x.Relationship is not null);
        RuleFor(x => x.Quote)
            .NotEmpty().WithMessage(ErrorCodes.QuoteRequired)
            .MaximumLength(MaxQuoteLength).WithMessage(ErrorCodes.QuoteTooLong);
        RuleFor(x => x.LinkedInUrl)
            .MaximumLength(MaxLinkedInUrlLength).WithMessage(ErrorCodes.LinkedInUrlTooLong)
            .Must(BeAnHttpsUrl).WithMessage(ErrorCodes.LinkedInUrlInvalid)
            .When(x => !string.IsNullOrWhiteSpace(x.LinkedInUrl));
        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0).WithMessage(ErrorCodes.DisplayOrderInvalid);
    }

    private static bool BeAnHttpsUrl(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;
}
