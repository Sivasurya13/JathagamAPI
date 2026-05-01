namespace Jathagam.Application.DTOs.Translations;

public record TranslationDto(
    string Key,
    string Language,
    string Value,
    string Context
);
