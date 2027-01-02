using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class StoreInstruction : InstructionBase
    {
        static private readonly HashSet<StoreInstructionType> definedTypes = [.. Enum.GetValues<StoreInstructionType>()];

        public StoreInstructionType InstructionType { get; }

        public byte Rs1 { get; }

        public byte Rs2 { get; }

        public UInt32 Immediate { get; }

        public StoreInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            InstructionType = (StoreInstructionType)funct3;
            Rs1 = rs1;
            Rs2 = rs2;

            UInt32 immediate = 0;
            immediate = BitCopier.SetBits(immediate, 0, 4, rd, 0);
            immediate = BitCopier.SetBits(immediate, 5, 11, funct7, 0, true);
            Immediate = immediate;

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(InstructionType))
            {
                throw new InvalidRv32InstructonException("Store instruction has a funct3 value that does not define a store type.");
            }
        }

        public enum StoreInstructionType : byte
        {
            StoreByte = 0b000,              // SB
            StoreHalfWord = 0b001,          // SH
            StoreWord = 0b010,              // SW
        }
    }
}
