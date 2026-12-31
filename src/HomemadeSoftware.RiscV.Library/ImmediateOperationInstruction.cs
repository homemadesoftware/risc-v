using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class ImmediateOperationInstruction : OperationBase
    {
        private readonly byte rd;
        private readonly byte rs1;
        private readonly UInt32 immediateValue;

        public ImmediateOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7) : base(funct3, funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            immediateValue = BitCopier.SetBits(immediateValue, 0, 4, rs2, 0);
            immediateValue = BitCopier.SetBits(immediateValue, 5, 11, funct7, 0, true);

            Validate(funct3, funct7);
        }

        static internal void Validate(byte funct3, UInt16 funct7)
        {
            var operationType = (OperationTypes)funct3;
            if (!definedOperationTypes.Contains(operationType))
            {
                throw new InvalidRv32InstructonException("Immediate operation has a funct3 value that does not define an operation type.");
            }

            // Only the shifts use bits 25-31 as funct7. For the other operations they are immediate bits.
            if (operationType == OperationTypes.ShiftLeftLogical && funct7 != Funct7Base)
            {
                throw new InvalidRv32InstructonException("Shift left logical immediate requires a funct7 value of 0000000.");
            }

            if (operationType == OperationTypes.ShiftRight && funct7 != Funct7Base && funct7 != Funct7Alternate)
            {
                throw new InvalidRv32InstructonException("Shift right immediate requires a funct7 value of 0000000 or 0100000.");
            }
        }
    }
}
