using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadInstruction : InstructionBase
    {
        private readonly byte rd;
        private readonly byte rs1;
        private readonly byte rs2;
        private readonly byte funct3;
        private readonly byte immediateValue;

        public LoadInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            this.rs2 = rs2;
            this.funct3 = funct3;
            immediateValue = (byte)BitCopier.SetBits(immediateValue, 0, 4, rs2, 0);
            immediateValue = (byte)BitCopier.SetBits(immediateValue, 5, 11, funct7, 0, true);
        }


        public LoadInstructionType InstructionType { get; init; }



        public enum LoadInstructionType : byte
        {
            LoadByte = 0b000,

            LoadHalfWord = 0b001,

            LoadWord = 0b010,

            LoadByteUnsigned = 0b100,

            LoadHalfWordUnsigned = 0b101,

        }




    }
}
