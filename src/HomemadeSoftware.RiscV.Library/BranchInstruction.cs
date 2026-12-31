using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BranchInstruction : InstructionBase
    {
        private readonly byte rs1;
        private readonly byte rs2;
        private readonly byte funct3;

        public BranchInstruction(byte rs1, byte rs2, byte funct3)
        {
            this.rs1 = rs1;
            this.rs2 = rs2;
            this.funct3 = funct3;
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
