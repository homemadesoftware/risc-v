using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public interface IVirtualMachine
    {
        UInt32 MemorySize { get; }

        UInt32 FetchInstruction(UInt32 address);

        UInt32 ReadWord(UInt32 address);

        UInt32 WriteWord(UInt32 address, UInt32 word);

        IHart[] Harts { get; }

        void SystemCall(ref IHart hart);

    }
}
