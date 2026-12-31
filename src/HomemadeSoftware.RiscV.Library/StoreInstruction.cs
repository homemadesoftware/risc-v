using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class StoreInstruction : InstructionBase
    {
        private readonly byte rs1;
        private readonly byte rs2;
        private readonly byte funct3;

        private readonly UInt32 immediate;

        public StoreInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            this.rs1 = rs1;
            this.rs2 = rs2;
            this.funct3 = funct3;
            InstructionType = (StoreInstructionType)funct3;

            immediate = BitCopier.SetBits(immediate, 0, 4, rd, 0);
            immediate = BitCopier.SetBits(immediate, 5, 11, funct7, 0, true);
        }

        public StoreInstructionType InstructionType { get; init; }



        public enum StoreInstructionType : byte
        {
            StoreByte = 0b000,

            StoreHalfWord = 0b001,

            StoreWord = 0b010,

        }




    }
}
