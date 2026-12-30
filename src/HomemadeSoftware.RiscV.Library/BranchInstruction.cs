using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BranchInstruction : InstructionBase
    {

        public BranchInstruction(byte funct3)
        {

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
