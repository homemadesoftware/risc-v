using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BitCopier
    {
        public static UInt32 SetBits(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, int takeFrom, bool signExtend = false)
        {
            int takeTo = takeFrom + (setTo - setFrom);
            var extracted = ExtractBits(sourceValue, takeFrom, takeTo);
            return SetBits(currentValue, setFrom, setTo, extracted, signExtend);
        }

        private static UInt32 ExtractBits(UInt32 value, int from, int to)
        {
            if (from < 0)
            {
                throw new ArgumentOutOfRangeException("from");
            }
            if (to > 31)
            {
                throw new ArgumentOutOfRangeException("to");
            }
            int range = to - from;
            if (range < 0)
            {
                throw new InvalidOperationException("Cannot extract bits when from > to");
            }
            if (range == 31)
            {
                return value;
            }
            UInt32 mask = (UInt32)(1 << (range + 1));
            mask -= 1;
            return ((value >> from) & mask);
        }

        private static UInt32 SetBits(UInt32 initialValue, int setFrom, int setTo, UInt32 sourceValue, bool signExtend)
        {
            if (setFrom < 0)
            {
                throw new ArgumentOutOfRangeException("setFrom");
            }
            if (setTo > 31)
            {
                throw new ArgumentOutOfRangeException("setTo");
            }
            int range = setTo - setFrom;
            if (range < 0)
            {
                throw new InvalidOperationException("Cannot set bits when setFrom > setTo");
            }
            if (range == 31)
            {
                return sourceValue;
            }

            UInt32 mask = (UInt32)(1 << (range + 1));
            mask -= 1;
            mask <<= setFrom;
            UInt32 invertedMask = UInt32.MaxValue & ~mask;
            UInt32 unsignedResult = (UInt32)(initialValue & invertedMask) | (UInt32)(sourceValue << setFrom);

            if (!signExtend || setTo == 31)
            {
                return unsignedResult;
            }

            mask = (UInt32)1 << setTo;
            if ((unsignedResult & mask) != mask)
            {
                return unsignedResult;
            }

            // Sign extend.
            mask = (UInt32)(1 << (setTo + 1));
            mask -= 1;
            mask = 0xffffffff & ~mask;
            UInt32 signedResult = unsignedResult | mask;
            return signedResult;
        }
    }
}
