using System;
using System.Collections.Generic;
using System.Text;
using static HomemadeSoftware.RiscV.Library.BranchInstruction;

namespace HomemadeSoftware.RiscV.Library
{
    public class MiscellanaousMemoryInstruction : InstructionBase
    {
        public MiscellanaousMemoryInstruction(byte funct3)
        {
            InstructionType = (MiscellanaousMemoryInstructionType)funct3;
        }

        public MiscellanaousMemoryInstructionType InstructionType { get; init; }

        public enum MiscellanaousMemoryInstructionType : byte
        {
            Fence = 0b000,
        }
    }
}
