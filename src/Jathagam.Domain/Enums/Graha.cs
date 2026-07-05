namespace Jathagam.Domain.Enums;

/// <summary>
/// The nine grahas (planets) used in Jyotisha calculations plus the Lagna (Ascendant).
/// Rahu and Ketu are shadow planets (lunar nodes) with no physical body.
/// Lagna (index 9) is added as a virtual planet for the planets table only;
/// it is excluded from Yoga/Dosha detection and chart layout building.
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
    Ketu = 8,    // South lunar node (descending)
    Lagna = 9    // Ascendant — virtual planet for display in planets table
}
