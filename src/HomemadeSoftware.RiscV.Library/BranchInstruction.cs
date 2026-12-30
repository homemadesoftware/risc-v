using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BranchInstruction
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

        public enum BranchInstructionType
        {
            BranchIfEqual,

            BranchIfNotEqual,

            BranchIfLessThan,

            BranchIfGreaterOrEqual,

            BranchIfLessThanUnsigned,

            BranchIfGreaterOrEqualUnsigned,

        }




    }
}
