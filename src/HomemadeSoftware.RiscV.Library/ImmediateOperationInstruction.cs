using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class ImmediateOperationInstruction : OperationBase
    {
        private const UInt16 Bit5Mask = 0b0100000;

        private readonly byte rd;
        private readonly byte rs1;
        private readonly UInt32 immediateValue;
        private readonly byte shamt;

        private bool bit5Set;

        public ImmediateOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7) : base(funct3)
        {
            this.rd = rd;
            this.rs1 = rs1;
            immediateValue = BitCopier.SetBits(immediateValue, 0, 4, rs2, 0);
            immediateValue = BitCopier.SetBits(immediateValue, 5, 11, funct7, 0, true);

            // For the shifts, rs2 holds the shift amount
            if (OperationType == OperationTypes.ShiftLeftLogical || OperationType == OperationTypes.ShiftRight)
            {
                shamt = rs2;
            }

            Validate(funct7);
        }

        private void Validate(UInt16 funct7)
        {
            switch (OperationType)
            {
                case OperationTypes.ShiftLeftLogical:
                    if (funct7 != 0)
                    {
                        throw new InvalidRv32InstructonException("Shift left logical immediate requires a funct7 value of 0000000.");
                    }
                    break;

                case OperationTypes.ShiftRight:
                    bit5Set = (funct7 & Bit5Mask) == Bit5Mask;

                    // Only funct7[5] may be set. It selects SRAI.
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

        public bool IsShiftRightArithmetic()
        {
            return bit5Set;
        }
    }
}
