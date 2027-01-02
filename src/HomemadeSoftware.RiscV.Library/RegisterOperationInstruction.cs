using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class RegisterOperationInstruction : OperationBase
    {
        private const UInt16 Bit5Mask = 0b0100000;

        private readonly byte rd;
        private readonly byte rs1;
        private readonly byte rs2;

        private bool bit5Set;

        public RegisterOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7) : base(funct3)
        {
            this.rd = rd;
            this.rs1 = rs1;
            this.rs2 = rs2;

            Validate(funct7);
        }

        private void Validate(UInt16 funct7)
        {
            bit5Set = (funct7 & Bit5Mask) == Bit5Mask;

            // Only funct7[5] may ever be set
            if ((funct7 & ~Bit5Mask) != 0)
            {
                throw new InvalidRv32InstructonException("Register operation has a funct7 value with bits other than funct7[5] set.");
            }

            switch (OperationType)
            {
                case OperationTypes.AddSub:
                case OperationTypes.ShiftRight:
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

        /// <summary>
        /// Returs true if the ADD operation is actually a SUB.
        /// </summary>
        /// <returns></returns>
        public bool IsSubtraction()
        {
            return bit5Set;
        }


    }
}
