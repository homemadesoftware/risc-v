using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BranchInstruction : InstructionBase
    {
        static private readonly HashSet<BranchInstructionType> definedTypes = [.. Enum.GetValues<BranchInstructionType>()];

        public BranchInstructionType InstructionType { get; }

        public byte Rs1 { get; }

        public byte Rs2 { get; }

        public UInt32 Immediate { get; }

        public BranchInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            InstructionType = (BranchInstructionType)funct3;
            Rs1 = rs1;
            Rs2 = rs2;

            UInt32 immediate = 0;
            immediate = BitCopier.SetBits(immediate, 1, 4, rd, 1);
            immediate = BitCopier.SetBits(immediate, 5, 10, funct7, 0);
            immediate = BitCopier.SetBits(immediate, 11, 11, rd, 0);
            immediate = BitCopier.SetBits(immediate, 12, 12, funct7, 6, true);
            Immediate = immediate;

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(InstructionType))
            {
                throw new InvalidRv32InstructonException("Branch instruction has a funct3 value that does not define a branch type.");
            }
        }

        public enum BranchInstructionType : byte
        {
            BranchIfEqual = 0b000,                      // BEQ
            BranchIfNotEqual = 0b001,                   // BNE
            BranchIfLessThan = 0b100,                   // BLT
            BranchIfGreaterOrEqual = 0b101,             // BGE
            BranchIfLessThanUnsigned = 0b110,           // BLTU
            BranchIfGreaterOrEqualUnsigned = 0b111,     // BGEU
        }
    }
}
