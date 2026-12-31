using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BranchInstruction : InstructionBase
    {
        static private readonly HashSet<BranchInstructionType> definedTypes = [.. Enum.GetValues<BranchInstructionType>()];

        private readonly byte rs1;
        private readonly byte rs2;
        private readonly byte funct3;
        private readonly UInt32 immediate;

        public BranchInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            this.rs1 = rs1;
            this.rs2 = rs2;
            this.funct3 = funct3;
            InstructionType = (BranchInstructionType)funct3;

            immediate = BitCopier.SetBits(immediate, 1, 4, rd, 1);
            immediate = BitCopier.SetBits(immediate, 5, 10, funct7, 0);
            immediate = BitCopier.SetBits(immediate, 11, 11, rd, 0);
            immediate = BitCopier.SetBits(immediate, 12, 12, funct7, 6, true);

            Validate(funct3);
        }

        static internal void Validate(byte funct3)
        {
            if (!definedTypes.Contains((BranchInstructionType)funct3))
            {
                throw new InvalidRv32InstructonException("Branch instruction has a funct3 value that does not define a branch type.");
            }
        }

        public BranchInstructionType InstructionType { get; init; }



        /*
            000 BEQ
            001 BNE
            100 BLT
            101 BGE
            110 BLTU
            111 BGEU
         */

        public enum BranchInstructionType : byte
        {
            BranchIfEqual = 0b000,

            BranchIfNotEqual = 0b001,

            BranchIfLessThan = 0b100,

            BranchIfGreaterOrEqual = 0b101,

            BranchIfLessThanUnsigned = 0b110,

            BranchIfGreaterOrEqualUnsigned = 0b111,

        }




    }
}
