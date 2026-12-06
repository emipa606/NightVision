using HarmonyLib;
using RimWorld;

namespace NightVision.Harmony;

[HarmonyPatch(typeof(Verb_MeleeAttack), "GetDodgeChance")]
public static class VerbMeleeAttack_GetDodgeChance
{
    public static void Postfix(
        ref float __result
    )
    {
        if (__result.IsTrivial() || CurrentStrike.GlowDiff.IsTrivial())
        {
            return;
        }

        __result = CombatHelpers.DodgeChanceFunction(__result, CurrentStrike.GlowDiff);
    }
}