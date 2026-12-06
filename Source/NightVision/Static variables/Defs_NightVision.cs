// Nightvision NightVisionStat.cs
// 
// 01 05 2018
// 
// 21 07 2018

using RimWorld;
using Verse;

namespace NightVision;

/// <summary>
///     Night vision defs
/// </summary>
[DefOf]
public static class Defs_NightVision
{
    // Stat defs used for stat reports
    public static readonly StatDef LightSensitivity = StatDef.Named("LightSensitivity");

    public static readonly StatDef NightVision = StatDef.Named("NightVision");

    // Surgery Recipe that is added to animals 
    public static RecipeDef ExtractTapetumLucidum;
}