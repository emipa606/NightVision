// Nightvision StatReportFor_NightVision_Combat.cs
// 
// 25 10 2018
// 
// 06 12 2018

using System.Text;
using RimWorld;
using Verse;

namespace NightVision;

public static class StatReportFor_NightVision_Combat
{
    private static bool ShowMeleeEffectsForPawn(Pawn pawn)
    {
        if (!Settings.CombatStore.MeleeHitEffectsEnabled.Value)
        {
            return false;
        }

        if (pawn?.story != null)
        {
            return !pawn.skills.GetSkill(SkillDefOf.Melee).TotallyDisabled;
        }

        return true;
    }

    private static bool ShowRangedEffectsForPawn(Pawn pawn)
    {
        if (pawn?.story != null)
        {
            return !pawn.skills.GetSkill(SkillDefOf.Shooting).TotallyDisabled;
        }

        return true;
    }

    public static string CombatPart(Pawn pawn, Comp_NightVision comp)
    {
        var strHelper = new CombatStatStrHelper();
        const float NoLight = 0f;
        const float FullLight = 1f;
        var noLightFactor = comp.FactorFromGlow(NoLight);
        var fullLightFactor = comp.FactorFromGlow(FullLight);


        CombatStatStrHelper.AddMainHeader();

        if (Settings.CombatStore.RangedHitEffectsEnabled.Value && ShowRangedEffectsForPawn(pawn))
        {
            CombatStatStrHelper.AddLine(Str_Combat.ShootTargetAtGlow());


            for (var i = 1; i <= 4; i++)
            {
                var hit = ShotReport.HitFactorFromShooter(pawn, i * 5);

                CombatStatStrHelper.AddLine(
                    Str_Combat.ShotChanceTransform(
                        i * 5,
                        hit,
                        CombatHelpers.HitChanceGlowTransform(hit,
                            noLightFactor),
                        CombatHelpers.HitChanceGlowTransform(hit,
                            fullLightFactor)
                    )
                );
            }

            CombatStatStrHelper.NextLine();
        }

        if (!Settings.CombatStore.MeleeHitEffectsEnabled.Value || !ShowMeleeEffectsForPawn(pawn))
        {
            return strHelper.ToString();
        }

        var pawnDodgeVal = pawn.GetStatValue(Defs_Rimworld.MeleeDodgeStat);
        var meleeHit = pawn.GetStatValue(Defs_Rimworld.MeleeHitStat);

        var caps = Settings.Store.MultiplierCaps;

        CombatStatStrHelper.AddLine(Str_Combat.StrikeTargetAtGlow());


        CombatStatStrHelper.AddLine(
            Str_Combat.StrikeChanceTransform(
                meleeHit,
                CombatHelpers.HitChanceGlowTransform(meleeHit,
                    noLightFactor),
                CombatHelpers.HitChanceGlowTransform(meleeHit,
                    fullLightFactor)
            )
        );

        CombatStatStrHelper.NextLine();

        CombatStatStrHelper.AddSurpriseAttackHeader();

        ///////////////////////////////////////////
        //// Surprise attack stats at 0% light ////

        var noLightSurpAttChance =
            CombatHelpers.SurpriseAttackChance(noLightFactor, caps.min);
        // attack vs pawn with minimum LM
        CombatStatStrHelper.AddSurpriseAttackRow(NoLight, noLightFactor, caps.min);

        // skip if we need more room to show dodge stats
        if (pawnDodgeVal.IsTrivial() && noLightSurpAttChance.IsNonTrivial())
        {
            //skip if chance was 0% vs pawn with min LM (as it won't be different
            // attack vs pawn with normal LM
            noLightSurpAttChance =
                CombatHelpers.SurpriseAttackChance(noLightFactor, 1f);

            CombatStatStrHelper.AddSurpriseAttackRow(NoLight, noLightFactor, 1);

            // skip as above
            if (noLightSurpAttChance.IsNonTrivial())
            {
                // attack vs pawn with max LM
                CombatStatStrHelper.AddSurpriseAttackRow(0, noLightFactor, caps.max);
            }
        }
        ////////////////////////////////////////////

        /////////////////////////////////////////////
        //// Surprise attack stats at 100% light ////

        // skip if we need more room to show dodge stats
        if (pawnDodgeVal.IsTrivial())
        {
            // attack vs pawn with min LM
            CombatStatStrHelper.AddSurpriseAttackRow(fullLightFactor, fullLightFactor, caps.min);
        }

        // attack vs pawn with normal LM
        CombatStatStrHelper.AddSurpriseAttackRow(fullLightFactor, fullLightFactor, 1f);
        CombatStatStrHelper.NextLine();
        /////////////////////////////////////////////

        /////////////////////////////////////////////
        ////             Dodge Stats             ////


        CombatStatStrHelper.AddDodgeHeader();

        // This pawns chance to dodge when attacked

        // attacked by pawn with min LM in no light
        CombatStatStrHelper.AddDodgeRow(NoLight, caps.min, noLightFactor, pawnDodgeVal);

        // skip if pawns dodge value is zero
        if (pawnDodgeVal.IsNonTrivial())
        {
            // attacked by pawn with normal LM in no light
            CombatStatStrHelper.AddDodgeRow(NoLight, 1f, noLightFactor, pawnDodgeVal);

            // attacked by pawn with max LM in no light
            CombatStatStrHelper.AddDodgeRow(NoLight, caps.max, noLightFactor, pawnDodgeVal);

            // attacked by pawn with min LM in no light
            CombatStatStrHelper.AddDodgeRow(FullLight, caps.min, fullLightFactor, pawnDodgeVal);
        }

        //attacked by pawn with normal LM in full light
        CombatStatStrHelper.AddDodgeRow(FullLight, 1, fullLightFactor, pawnDodgeVal);

        return strHelper.ToString();
    }

    public static string RangedCoolDown(Pawn pawn, int skillLevel)
    {
        var strHelper = new CombatStatStrHelper();
        var glow = GlowFor.GlowAt(pawn);
        var glowFactor = GlowFor.FactorOrFallBack(pawn, glow);

        CombatStatStrHelper.AddRangedCdRow(glow, skillLevel, glowFactor);

        glow = 1f;
        glowFactor = GlowFor.FactorOrFallBack(pawn, glow);

        CombatStatStrHelper.AddRangedCdRow(glow, skillLevel, glowFactor);

        glow = 0f;
        glowFactor = GlowFor.FactorOrFallBack(pawn, glow);

        CombatStatStrHelper.AddRangedCdRow(glow, skillLevel, glowFactor);


        return strHelper.ToString();
    }

    private class CombatStatStrHelper
    {
        private static StringBuilder sb;

        public CombatStatStrHelper()
        {
#if RW10
                sb = new StringBuilder();

#else
            if (sb == null)
            {
                sb = new StringBuilder();
            }
            else
            {
                sb.Clear();
            }
#endif
        }

        public static void NextLine()
        {
            sb.AppendLine();
        }

        public static void AddLine(string line)
        {
            sb.AppendLine(line);
        }


        public static void AddMainHeader()
        {
            AddLine(Str_Combat.LMDef);
            AddLine(Str_Combat.AnimalAndMechNote);
            NextLine();
            AddLine(Str_Combat.HitChanceTitle.PadLeft(20, '-').PadRight(30, '-'));
            AddLine(Str_Combat.HitChanceHeader());
        }

        public static void AddSurpriseAttackHeader()
        {
            AddLine(
                Str_Combat.SurpriseAttackTitle.PadLeft(20, '-').PadRight(30, '-')
            );

            AddLine(Str_Combat.SurpriseAtkDesc());
            AddLine(Str_Combat.SurpriseAtkChance());
            NextLine();
            AddLine(Str_Combat.SurpriseAtkCalcHeader());
        }

        public static void AddSurpriseAttackRow(float glow, float atkLM, float defLM)
        {
            var chance = CombatHelpers.SurpriseAttackChance(atkLM, defLM);
            AddLine(Str_Combat.SurpriseAtkCalcRow(glow, atkLM, defLM, chance));
        }

        public static void AddDodgeHeader()
        {
            AddLine(Str_Combat.DodgeTitle.PadLeft(20, '-').PadRight(30, '-')
            );

            AddLine(Str_Combat.Dodge());
            NextLine();

            AddLine(Str_Combat.DodgeCalcHeader());
        }

        public static void AddDodgeRow(float glow, float atkLM, float defLM, float baseDodge)
        {
            AddLine(Str_Combat.DodgeCalcRow(glow, atkLM, defLM, baseDodge,
                CombatHelpers.DodgeChanceFunction(baseDodge, atkLM - defLM)));
        }

        public static void AddRangedCdRow(float glow, int skill, float glowFactor)
        {
            AddLine(Str_Combat.RangedCooldown(glow, skill, CombatHelpers.RangedCooldownMultiplier(skill, glowFactor)));
        }

        public void AddRangedCdDemo(float glow, int skill, float glowFactor)
        {
            AddLine(Str_Combat.RangedCooldownDemo(glow, CombatHelpers.RangedCooldownMultiplier(skill, glowFactor)));
        }


        public override string ToString()
        {
            return sb.ToString();
        }
    }
}