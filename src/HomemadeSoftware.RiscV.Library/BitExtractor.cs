using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BitExtractor
    {
        /// <summary>
        /// Extracts the given bits, shifted to the right, from the given value
        /// </summary>
        /// <param name="value"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        static public UInt32 ExtractBits(UInt32 value, int from, int to)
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


    }
}
