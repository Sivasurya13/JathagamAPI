namespace Jathagam.Domain.Enums;

/// <summary>
/// Supported ayanamsa (precession correction) systems.
/// Lahiri is the most commonly used in South Indian astrology.
/// </summary>
public enum Ayanamsa
{
    Lahiri = 0,   // Chitrapaksha — official government of India standard
    Raman = 1,    // B.V. Raman's ayanamsa
    KrishnamurtiPaddhati = 2  // KP system
}
