using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Calculates Vastu (directional Vedic energy) details for a birth chart.
///
/// Entrance direction : Based on Lagna Rasi element.
///   Fire  (Mesha, Simha, Dhanus)   → East
///   Earth (Rishabha, Kanya, Makara) → South
///   Air   (Mithuna, Tula, Kumbha)   → West   ← matches Libra/Tula output
///   Water (Kataka, Vrishchika, Meena) → North
///
/// Lucky colors       : Primary colors of the Lagna lord planet.
/// Deity suggestion   : Traditional Kula Deivam mapping for the Lagna Rasi.
/// </summary>
internal static class VastuDetailsCalculator
{
    internal static VastuDetailsDto Calculate(Rasi lagnaRasi)
    {
        string direction      = GetEntranceDirection(lagnaRasi);
        string directionTamil = VedicNames.DirectionTamil.GetValueOrDefault(direction, direction);

        Graha lagnaLord        = VedicNames.RasiLord[lagnaRasi];
        string[] colors        = VedicNames.PlanetColors.GetValueOrDefault(lagnaLord, []);
        string[] colorsTamil   = VedicNames.PlanetColorsTamil.GetValueOrDefault(lagnaLord, []);

        string deity      = VedicNames.RasiDeity.GetValueOrDefault(lagnaRasi, "Vishnu");
        string deityTamil = VedicNames.RasiDeityTamil.GetValueOrDefault(lagnaRasi, "விஷ்ணு");

        return new VastuDetailsDto(
            EntranceDirection:      direction,
            EntranceDirectionTamil: directionTamil,
            LuckyColors:            colors,
            LuckyColorsTamil:       colorsTamil,
            Deity:                  deity,
            DeityTamil:             deityTamil,
            LagnaLord:              lagnaLord.ToString(),
            LagnaLordTamil:         VedicNames.GrahaTamilNames.GetValueOrDefault(lagnaLord, lagnaLord.ToString())
        );
    }

    private static string GetEntranceDirection(Rasi rasi) =>
        RasiMapper.GetElement(rasi) switch
        {
            RasiElement.Fire  => "East",
            RasiElement.Earth => "South",
            RasiElement.Air   => "West",
            RasiElement.Water => "North",
            _                 => "East"
        };
}
