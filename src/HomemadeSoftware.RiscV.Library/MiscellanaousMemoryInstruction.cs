using System;
using System.Collections.Generic;
using System.Text;
using static HomemadeSoftware.RiscV.Library.BranchInstruction;

namespace HomemadeSoftware.RiscV.Library
{
    public class MiscellanaousMemoryInstruction : InstructionBase
    {
        static private readonly HashSet<MiscellanaousMemoryInstructionType> definedTypes = [.. Enum.GetValues<MiscellanaousMemoryInstructionType>()];
        
        public MiscellanaousMemoryInstructionType InstructionType { get; private set; }


        public MiscellanaousMemoryInstruction(byte funct3)
        {
            ValidateAndAssign(funct3);
        }

        private void ValidateAndAssign(byte funct3)
        {
            InstructionType = (MiscellanaousMemoryInstructionType)funct3;
            if (!definedTypes.Contains((MiscellanaousMemoryInstructionType)funct3))
            {
                throw new InvalidRv32InstructonException("Miscellaneous memory instruction has a funct3 value that does not define a memory ordering instruction.");
            }
        }

        public enum MiscellanaousMemoryInstructionType : byte
        {
            Fence = 0b000,
        }
    }
}
