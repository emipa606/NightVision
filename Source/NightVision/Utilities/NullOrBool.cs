// Nightvision NullOrBool.cs
// 
// 19 10 2018
// 
// 19 10 2018

namespace NightVision;

/// <summary>
///     Three valued bool
/// </summary>
public enum TriBool : sbyte
{
    False = 0,
    True = 1,
    Undefined = -1
}

/// <summary>
///     Extensions for the TriBool enum.
/// </summary>
public static class TriBoolExtensions
{
    extension(TriBool val)
    {
        public bool IsUndefined()
        {
            return val == TriBool.Undefined;
        }

        public bool IsTrue()
        {
            return val == TriBool.True;
        }

        /// <returns>True if val == (False OR Undefined)</returns>
        public bool IsNotTrue()
        {
            return val != TriBool.True;
        }

        public bool IsFalse()
        {
            return val == TriBool.False;
        }

        /// <returns>True if val == (True OR Undefined)</returns>
        public bool IsNotFalse()
        {
            return val != TriBool.False;
        }
    }

    extension(ref TriBool val)
    {
        public void MakeTrue()
        {
            val = TriBool.True;
        }

        public void MakeFalse()
        {
            val = TriBool.False;
        }
    }
}