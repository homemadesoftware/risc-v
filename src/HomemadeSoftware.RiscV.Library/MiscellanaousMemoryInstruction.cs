using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class MiscellanaousMemoryInstruction : InstructionBase
    {
        static private readonly HashSet<MiscellanaousMemoryInstructionType> definedTypes = [.. Enum.GetValues<MiscellanaousMemoryInstructionType>()];

        public MiscellanaousMemoryInstructionType InstructionType { get; }

        public MiscellanaousMemoryInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            // FENCE keeps no fields: rd and rs1 are reserved, and fm, pred and succ only order memory accesses
            InstructionType = (MiscellanaousMemoryInstructionType)funct3;

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(InstructionType))
            {
                throw new InvalidRv32InstructonException("Miscellaneous memory instruction has a funct3 value that does not define a memory ordering instruction.");
            }
        }

        public enum MiscellanaousMemoryInstructionType : byte
        {
            Fence = 0b000,                  // FENCE
        }
    }
}
