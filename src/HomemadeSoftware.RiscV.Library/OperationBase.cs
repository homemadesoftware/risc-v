using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public abstract class OperationBase : InstructionBase
    {
        static private readonly HashSet<OperationTypes> definedOperationTypes = [.. Enum.GetValues<OperationTypes>()];

        public OperationBase(byte funct3)
        {
            ValidateAndAssign(funct3);
        }

        private void ValidateAndAssign(byte funct3)
        {
            OperationType = (OperationTypes)funct3;
            if (!definedOperationTypes.Contains(OperationType))
            {
                throw new InvalidRv32InstructonException("Operation instruction has a funct3 value that is invalid");
            }

            // funct7 rules differ between OP and OP-IMM, so each derived class validates funct7 itself
        }

        public OperationTypes OperationType { get; private set; }

        
        /*  
         *  000 ADD/SUB
         *  001 SLL
         *  010 SLT 
         *  011 SLTU
         *  100 XOR 
         *  101 SRL/SRA
         *  110 OR
         *  111 AND
         */

        public enum OperationTypes : byte
        {
            AddSub = 0b000,

            ShiftLeftLogical = 0b001,

            SetLessThan = 0b010,

            SetLessThanUnsigned = 0b011,

            XOr = 0b100,

            ShiftRight = 0b101,

            Or = 0b110,

            And = 0b111,
        }
    }
}
