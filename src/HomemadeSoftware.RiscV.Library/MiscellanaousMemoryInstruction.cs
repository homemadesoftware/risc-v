using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class MiscellanaousMemoryInstruction : InstructionBase
    {
        static private readonly HashSet<MiscellanaousMemoryInstructionType> definedTypes = [.. Enum.GetValues<MiscellanaousMemoryInstructionType>()];

        private readonly MiscellanaousMemoryInstructionType _instructionType;
        private readonly UInt32 _predecessor;
        private readonly UInt32 _successor;

        public MiscellanaousMemoryInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            // rd and rs1 are reserved. succ = imm[0:3], pred = imm[4:7], fm = imm[8:11] (fm is not kept).
            _instructionType = (MiscellanaousMemoryInstructionType)funct3;

            _successor = BitCopier.SetBits(_successor, 0, 3, rs2, 0);
            _predecessor = BitCopier.SetBits(_predecessor, 0, 0, rs2, 4);
            _predecessor = BitCopier.SetBits(_predecessor, 1, 3, funct7, 0);

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(_instructionType))
            {
                throw new InvalidRv32InstructonException("Miscellaneous memory instruction has a funct3 value that does not define a memory ordering instruction.");
            }
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            // This is a NOOP
            return true;
        }

        public override string ToString()
        {
            return $"fence {AccessSet(_predecessor)},{AccessSet(_successor)}";
        }

        static private string AccessSet(UInt32 bits)
        {
            // Bits 3 to 0 of pred and succ are device input, device output, memory reads and memory writes
            const string Letters = "iorw";

            var text = new StringBuilder();
            for (int bit = 3; bit >= 0; bit--)
            {
                if ((bits & (1u << bit)) != 0) text.Append(Letters[3 - bit]);
            }

            // objdump writes an empty set as "unknown"
            return text.Length > 0 ? text.ToString() : "unknown";
        }

        public enum MiscellanaousMemoryInstructionType : byte
        {
            Fence = 0b000,                  // FENCE
        }
    }
}
