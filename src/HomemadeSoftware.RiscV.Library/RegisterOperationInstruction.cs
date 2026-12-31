using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class RegisterOperationInstruction : OperationBase
    {
        private readonly byte rd;
        private readonly byte rs1;
        private readonly byte rs2;

        public RegisterOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7) : base(funct3, funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            this.rs2 = rs2;

            Validate(funct3, funct7);
        }

        static internal void Validate(byte funct3, UInt16 funct7)
        {
            var operationType = (OperationTypes)funct3;
            if (!definedOperationTypes.Contains(operationType))
            {
                throw new InvalidRv32InstructonException("Register operation has a funct3 value that does not define an operation type.");
            }

            if (funct7 == Funct7Base) return;

            if (funct7 == Funct7Alternate && (operationType == OperationTypes.AddSub || operationType == OperationTypes.ShiftRight)) return;

            throw new InvalidRv32InstructonException("Register operation has a funct7 value that is not valid for its funct3 value.");
        }

        /// <summary>
        /// Returs true if the ADD operation is actually a SUB.
        /// </summary>
        /// <returns></returns>
        public bool IsSubtraction()
        {
            return bit5set;
        }


    }
}
