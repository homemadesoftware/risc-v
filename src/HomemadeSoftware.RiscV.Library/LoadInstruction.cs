using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadInstruction : InstructionBase
    {
        static private readonly HashSet<LoadInstructionType> definedTypes = [.. Enum.GetValues<LoadInstructionType>()];

        private readonly byte rd;
        private readonly byte rs1;
        private readonly UInt32 immediateValue;

        public LoadInstructionType InstructionType { get; private set; }

        public LoadInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            immediateValue = BitCopier.SetBits(immediateValue, 0, 4, rs2, 0);
            immediateValue = BitCopier.SetBits(immediateValue, 5, 11, funct7, 0, true);

            ValidateAndAssign(funct3);
        }

        private void ValidateAndAssign(byte funct3)
        {
            InstructionType = (LoadInstructionType)funct3;
            if (!definedTypes.Contains((LoadInstructionType)funct3))
            {
                throw new InvalidRv32InstructonException("Load instruction has a funct3 value that does not define a load type.");
            }
        }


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
