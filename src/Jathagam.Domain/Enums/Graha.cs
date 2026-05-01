namespace Jathagam.Domain.Enums;

/// <summary>
/// The nine grahas (planets) used in Jyotisha calculations.
/// Rahu and Ketu are shadow planets (lunar nodes) with no physical body.
/// </summary>
public enum Graha
{
    Sun = 0,
    Moon = 1,
    Mars = 2,
    Mercury = 3,
    Jupiter = 4,
    Venus = 5,
    Saturn = 6,
    Rahu = 7,    // North lunar node (ascending)
    Ketu = 8     // South lunar node (descending)
}
