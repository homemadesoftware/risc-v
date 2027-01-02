using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadInstruction : InstructionBase
    {
        static private readonly HashSet<LoadInstructionType> definedTypes = [.. Enum.GetValues<LoadInstructionType>()];

        public LoadInstructionType InstructionType { get; }

        public byte Rd { get; }

        public byte Rs1 { get; }

        public UInt32 Immediate { get; }

        public LoadInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            InstructionType = (LoadInstructionType)funct3;
            Rd = rd;
            Rs1 = rs1;

            UInt32 immediate = 0;
            immediate = BitCopier.SetBits(immediate, 0, 4, rs2, 0);
            immediate = BitCopier.SetBits(immediate, 5, 11, funct7, 0, true);
            Immediate = immediate;

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(InstructionType))
            {
                throw new InvalidRv32InstructonException("Load instruction has a funct3 value that does not define a load type.");
            }
        }

        public enum LoadInstructionType : byte
        {
            LoadByte = 0b000,               // LB
            LoadHalfWord = 0b001,           // LH
            LoadWord = 0b010,               // LW
            LoadByteUnsigned = 0b100,       // LBU
            LoadHalfWordUnsigned = 0b101,   // LHU
        }
    }
}
