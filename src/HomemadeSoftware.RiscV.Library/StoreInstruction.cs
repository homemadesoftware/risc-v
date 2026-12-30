using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class StoreInstruction : InstructionBase
    {

        public StoreInstruction(byte funct3)
        {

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
