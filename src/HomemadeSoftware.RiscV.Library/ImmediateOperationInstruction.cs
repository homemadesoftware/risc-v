using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class ImmediateOperationInstruction : OperationBase
    {
        private const UInt16 Bit5Mask = 0b0100000;

        private readonly bool bit5Set;

        public byte Rd { get; }

        public byte Rs1 { get; }

        public UInt32 Immediate { get; }

        public byte Shamt { get; }

        public bool IsShiftRightArithmetic => InstructionType == OperationType.ShiftRight && bit5Set;

        public ImmediateOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7) : base(funct3)
        {
            Rd = rd;
            Rs1 = rs1;

            UInt32 immediate = 0;
            immediate = BitCopier.SetBits(immediate, 0, 4, rs2, 0);
            immediate = BitCopier.SetBits(immediate, 5, 11, funct7, 0, true);
            Immediate = immediate;

            // For the shifts, rs2 holds the shift amount and funct7[5] selects SRAI
            if (InstructionType == OperationType.ShiftLeftLogical || InstructionType == OperationType.ShiftRight)
            {
                Shamt = rs2;
                bit5Set = (funct7 & Bit5Mask) == Bit5Mask;
            }

            Validate(funct7);
        }

        private void Validate(UInt16 funct7)
        {
            switch (InstructionType)
            {
                case OperationType.ShiftLeftLogical:
                    if (funct7 != 0)
                    {
                        throw new InvalidRv32InstructonException("Shift left logical immediate requires a funct7 value of 0000000.");
                    }
                    break;

                case OperationType.ShiftRight:
                    // Only funct7[5] may be set
                    if ((funct7 & ~Bit5Mask) != 0)
                    {
                        throw new InvalidRv32InstructonException("Shift right immediate has a funct7 value with bits other than funct7[5] set.");
                    }
                    break;

                default:
                    // Only the shifts have a funct7. For the other operations these bits are part of the immediate.
                    break;
            }
        }
    }
}
