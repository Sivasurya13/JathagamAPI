using FluentValidation;
using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;

namespace Jathagam.Application.Validators;

public class BirthInputValidator : AbstractValidator<BirthInputDto>
{
    private static readonly string[] ValidLanguages = ["ta", "en"];

    public BirthInputValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Invalid gender value.");

        RuleFor(x => x.DateOfBirth)
            .Must(d => d <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth cannot be in the future.")
            .Must(d => d >= new DateOnly(1800, 1, 1))
            .WithMessage("Date of birth must be after 1800.");

        RuleFor(x => x.TimeOfBirth)
            .NotEmpty()
            .When(x => !x.IsUnknownTime)
            .WithMessage("Time of birth is required when birth time is known.");

        RuleFor(x => x.BirthplaceName)
            .NotEmpty().WithMessage("Birthplace name is required.")
            .MaximumLength(300);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");

        RuleFor(x => x.TimezoneId)
            .NotEmpty().WithMessage("Timezone ID is required.")
            .MaximumLength(100)
            .Must(BeValidTimezoneId).WithMessage("Invalid IANA timezone identifier.");

        RuleFor(x => x.Language)
            .Must(lang => ValidLanguages.Contains(lang))
            .WithMessage("Language must be 'ta' or 'en'.");

        RuleFor(x => x.ChartStyle)
            .IsInEnum().WithMessage("Invalid chart style.");

        RuleFor(x => x.Ayanamsa)
            .IsInEnum().WithMessage("Invalid ayanamsa.");
    }

    private static bool BeValidTimezoneId(string timezoneId)
    {
        if (string.IsNullOrWhiteSpace(timezoneId)) return false;
        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
