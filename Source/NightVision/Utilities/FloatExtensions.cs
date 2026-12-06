using System;
using Verse;

namespace NightVision;

/// <summary>
///     This Mod rounds to two decimal places, equivalent to a whole percentile
/// </summary>
public static class FloatExtensions
{
    public static bool ApproxEq<T>(this T value, T other)
    {
        switch (value)
        {
            case float figure when other is float otherFigure:
                return figure.ApproxEq(otherFigure);
            case FloatRange range when other is FloatRange otherRange:
                return range.min.ApproxEq(otherRange.min) && range.max.ApproxEq(otherRange.max);
            default:
                return value.Equals(other);
        }
    }


    extension(float glow)
    {
        public bool GlowIsDarkOrBright()
        {
            return glow.GlowIsDarkness() || glow.GlowIsBright();
        }

        public bool GlowIsDarkness()
        {
            return glow < Constants.MIN_GLOW_NO_GLOW - Constants.NV_EPSILON;
        }

        public bool GlowIsBright()
        {
            return glow > Constants.MAX_GLOW_NO_GLOW + Constants.NV_EPSILON;
        }

        public bool GlowIsTrivial()
        {
            return !glow.GlowIsDarkOrBright();
        }

        public bool FactorIsNonTrivial()
        {
            return !glow.FactorIsTrivial();
        }

        public bool FactorIsTrivial()
        {
            return glow.ApproxEq(Constants.TRIVIAL_FACTOR);
        }

        public bool IsTrivial()
        {
            return Math.Abs(glow) < Constants.NV_EPSILON;
        }

        public bool ApproxEq(float other)
        {
            return (glow - other).IsTrivial();
        }

        public bool IsNonTrivial()
        {
            return !glow.IsTrivial();
        }

        public string ToStringSignedWholePercent()
        {
            return glow.ToString("+0%;-0%;0%");
        }
    }
}