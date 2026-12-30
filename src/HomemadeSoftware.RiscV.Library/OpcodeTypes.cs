using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    internal enum OpcodeTypes : byte
    {
        Load = 0b0000011,

        MemoryFence = 0b0001111,

        ImmediateOperation = 0b0010011,

        AddUpperToPc = 0b0010111,

        Store = 0b0100011,

        RegisterOperation = 0b0110011,

        LoadUpper = 0b0110111,

        Branch = 0b1100011,

        JumpAndLinkRegister = 0b1100111,

        JumpAndLink = 0b1101111,

        System = 0b1110011,

    }
}
