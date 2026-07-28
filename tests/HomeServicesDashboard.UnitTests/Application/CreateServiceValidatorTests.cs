using FluentValidation.TestHelper;
using HomeServicesDashboard.Application.Features.Services.CreateService;

namespace HomeServicesDashboard.UnitTests.Application;

public sealed class CreateServiceValidatorTests
{
    private readonly CreateServiceValidator validator = new();

    [Fact]
    public void ValidateHasUrlErrorForJavascriptUrl()
    {
        var command = new CreateServiceCommand("Unsafe", null, "javascript:alert(1)", null, null);

        var result = validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(candidate => candidate.Url);
    }

    [Fact]
    public void ValidateHasIconErrorForInvalidMudIconName()
    {
        var command = new CreateServiceCommand("Service", null, "https://example.com", null, "<svg>");

        var result = validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(candidate => candidate.Icon);
    }

    [Fact]
    public void ValidateAcceptsWhitespaceForOptionalIcon()
    {
        var command = new CreateServiceCommand("Service", null, "https://example.com", null, "   ");

        var result = validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(candidate => candidate.Icon);
    }
}
