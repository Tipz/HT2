using System.Linq.Expressions;
using FluentValidation;
using HomeServicesDashboard.Domain;
using HomeServicesDashboard.Domain.Services;

namespace HomeServicesDashboard.Application.Features.Services;

internal static class ServiceValidationRules
{
    private const string IconPattern = @"^Icons\.Material\.(Filled|Outlined|Rounded|Sharp|TwoTone)\.[A-Za-z][A-Za-z0-9]*$";

    public static void Apply<T>(
        AbstractValidator<T> validator,
        Expression<Func<T, string>> name,
        Expression<Func<T, string?>> description,
        Expression<Func<T, string>> url,
        Expression<Func<T, string?>> icon,
        Expression<Func<T, string>> accent,
        Expression<Func<T, int>> sortOrder)
    {
        Func<T, string?> iconAccessor = icon.Compile();

        validator.RuleFor(name)
            .NotEmpty()
            .MaximumLength(ModelLimits.ServiceName)
            .WithName("Name");

        validator.RuleFor(description)
            .MaximumLength(ModelLimits.ServiceDescription)
            .WithName("Description");

        validator.RuleFor(url)
            .NotEmpty()
            .MaximumLength(ModelLimits.ServiceUrl)
            .Must(value => ServiceUrlNormalizer.TryNormalize(value, out _))
            .WithMessage("URL must be an absolute HTTP or HTTPS address without credentials.")
            .WithName("Url");

        validator.RuleFor(icon)
            .MaximumLength(ModelLimits.ServiceIcon)
            .Matches(IconPattern)
            .When(request => !string.IsNullOrWhiteSpace(iconAccessor(request)))
            .WithMessage("Icon must be a MudBlazor Material icon name.")
            .WithName("Icon");

        validator.RuleFor(accent)
            .NotEmpty()
            .MaximumLength(ModelLimits.ServiceAccent)
            .Must(ServiceAccent.IsAllowed)
            .WithMessage("Accent must be one of the supported values.")
            .WithName("Accent");

        validator.RuleFor(sortOrder)
            .GreaterThanOrEqualTo(0)
            .WithName("SortOrder");
    }
}
