using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public interface IHart
    {
        public const int RegisterCount = 32;

        int Index { get; }

        UInt32 GetRegisterValue(int index);

        UInt32 SetRegisterValue(int index, UInt32 value);

        UInt32 GetProgramCounter();

        UInt32 SetProgramCounter(UInt32 value);

    }
}
