using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class RegisterOperationInstruction : OperationBase
    {
        private const UInt16 Bit5Mask = 0b0100000;

        private readonly bool bit5Set;

        public byte Rd { get; }

        public byte Rs1 { get; }

        public byte Rs2 { get; }

        public bool IsSubtraction => InstructionType == OperationType.AddSub && bit5Set;

        public bool IsShiftRightArithmetic => InstructionType == OperationType.ShiftRight && bit5Set;

        public RegisterOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7) : base(funct3)
        {
            Rd = rd;
            Rs1 = rs1;
            Rs2 = rs2;
            bit5Set = (funct7 & Bit5Mask) == Bit5Mask;

            Validate(funct7);
        }

        private void Validate(UInt16 funct7)
        {
            // Only funct7[5] may ever be set
            if ((funct7 & ~Bit5Mask) != 0)
            {
                throw new InvalidRv32InstructonException("Register operation has a funct7 value with bits other than funct7[5] set.");
            }

            switch (InstructionType)
            {
                case OperationType.AddSub:
                case OperationType.ShiftRight:
                    // funct7[5] selects SUB or SRA
                    break;

                default:
                    if (bit5Set)
                    {
                        throw new InvalidRv32InstructonException("Register operation has funct7[5] set, which is only valid for SUB and SRA.");
                    }
                    break;
            }
        }
    }
}
