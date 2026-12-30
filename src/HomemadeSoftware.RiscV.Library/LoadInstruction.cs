using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadInstruction : InstructionBase
    {

        public LoadInstruction(byte funct3)
        {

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
