// Nightvision CombatHelpers.cs
// 
// 26 09 2018
// 
// 20 10 2018

using System;
using UnityEngine;
using Verse;

namespace NightVision;

[NVHasSettingsDependentField]
public static class CombatHelpers
{
    private static FloatRange MultiplierCaps => Settings.Store.MultiplierCaps;

    [field: NVSettingsDependentField]
    private static float DodgeXCoeff
    {
        get
        {
            if (field < 0)
            {
                field = Settings.CombatStore.DodgeCurviness.Value / MultiplierCaps.Span;
            }

            return field;
        }
        set;
    } = Settings.CombatStore.DodgeCurviness.Value / MultiplierCaps.Span;

    [field: NVSettingsDependentField]
    private static float AttXCoeff
    {
        get
        {
            if (!(field < -1))
            {
                return field;
            }

            field = Settings.CombatStore.HitCurviness.Value / MultiplierCaps.Span;

            return field;
        }
        set;
    } = Settings.CombatStore.HitCurviness.Value / MultiplierCaps.Span;

    [field: NVSettingsDependentField]
    public static float ChanceOfSurpriseAttFactor
    {
        get
        {
            if (field < -1)
            {
                field = Settings.CombatStore.SurpriseAttackMultiplier.Value;
            }

            return field;
        }
        set;
    } = Settings.CombatStore.SurpriseAttackMultiplier.Value;

    [field: NVSettingsDependentField]
    public static float RangedCooldownMultiplierBad
    {
        get
        {
            if (!(field < -1))
            {
                return field;
            }

            if (Settings.CombatStore.RangedCooldownLinkedToCaps.Value)
            {
                field = 1 / MultiplierCaps.min;
            }
            else
            {
                field = Settings.CombatStore.RangedCooldownMinAndMax.Value.max / 100f;
            }

            return field;
        }
        set;
    }

    [field: NVSettingsDependentField]
    private static float RangedCooldownMultiplierGood
    {
        get
        {
            if (!(field < -1))
            {
                return field;
            }

            if (Settings.CombatStore.RangedCooldownLinkedToCaps.Value)
            {
                field = 1 / MultiplierCaps.max;
            }
            else
            {
                field = Settings.CombatStore.RangedCooldownMinAndMax.Value.min / 100f;
            }

            return field;
        }
    }

    public static float HitChanceGlowTransform(float hitChance, float attGlowFactor)
    {
        if (hitChance + 0.001f > 1)
        {
            return hitChance;
        }

        return 1 / (1 + (((1 / hitChance) - 1) * (float)Math.Exp(-1 * AttXCoeff * (attGlowFactor - 1))));
    }

    public static string NightVisionTooltipElement(Thing target)
    {
        var result = "";
        // 16.08.2021 RW1.3 replaced .forcedMissRadius with public property
        if (CurrentShot.NoShot || CurrentShot.Verb.verbProps.ForcedMissRadius > 0.5f ||
            CurrentShot.GlowFactor.FactorIsTrivial())
        {
            return result;
        }

        result += $"   {Str_Combat.AimFactorFromLight(GlowFor.GlowAt(target), CurrentShot.PseudoMultiplier())}";

        return result;
    }

    public static float AdjustCooldownForGlow(float rangedCooldown, Pawn pawn)
    {
        if (pawn == null || pawn.TryGetComp<Comp_NightVision>() is not { } comp)
        {
            return rangedCooldown;
        }

        var glowGrid = pawn.Map?.glowGrid;

        if (glowGrid == null)
        {
            return rangedCooldown;
        }

        var glow = glowGrid.GroundGlowAt(pawn.Position);

        if (!glow.GlowIsDarkOrBright())
        {
            return rangedCooldown;
        }

        var glF = comp.FactorFromGlow(glow);

        var skillLevel = pawn.skills.GetSkill(Defs_Rimworld.ShootSkill).Level;

        return rangedCooldown * RangedCooldownMultiplier(skillLevel, glF);
    }

    public static float GlowFactorForPawnAtTarget(Pawn pawn, LocalTargetInfo target, Comp_NightVision comp)
    {
        return comp.FactorFromGlow(GlowFor.GlowAt(pawn.Map, target.Cell));
    }


    /// <summary>
    ///     if glow factor is &lt; 1f then result is &gt; 1f and tends towards 1f as skill tends towards 20.
    ///     if glow factor is &gt; 1f then result is &lt; 1f and tends towards reciprocal of max glow factor as skill tends
    ///     towards 20.
    /// </summary>
    /// <param name="skill"></param>
    /// <param name="glowFactor"></param>
    /// <returns></returns>
    public static float RangedCooldownMultiplier(int skill, float glowFactor)
    {
        switch (glowFactor)
        {
            case < 1f - Constants.NV_EPSILON:
                return 1 + ((1 - glowFactor) * RangedCooldownMultiplierBad * (1 - (float)Math.Sqrt(0.05f * skill)));
            case > 1f + Constants.NV_EPSILON:
                return 1 + ((1 - glowFactor) * RangedCooldownMultiplierGood * (float)Math.Sqrt(0.05f * skill));
            default:
                return 1;
        }
    }

    public static float SurpriseAttackChance(float atkGlowFactor, float defGlowFactor)
    {
        return SurpriseAttackChance(atkGlowFactor - defGlowFactor);
    }

    /// <summary>
    ///     Surprise attack chance can never be negative
    /// </summary>
    /// <param name="glowFactorDelta">attacker's - defender's</param>
    /// <returns></returns>
    public static float SurpriseAttackChance(float glowFactorDelta)
    {
        return Mathf.Clamp01(glowFactorDelta) * ChanceOfSurpriseAttFactor;
    }


    /// <param name="orgDodge">defenders dodge chance</param>
    /// <param name="glowFactorDelta">AttGlowFactor - DefGlowFactor</param>
    /// <returns></returns>
    public static float DodgeChanceFunction(float orgDodge, float glowFactorDelta)
    {
        if (glowFactorDelta.IsTrivial())
        {
            return orgDodge;
        }

        return 2 * orgDodge / (1 + (float)Math.Exp(DodgeXCoeff * glowFactorDelta));
    }
}