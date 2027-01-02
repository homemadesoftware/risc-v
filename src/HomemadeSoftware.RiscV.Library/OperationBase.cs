using System;
using System.Collections.Generic;
using System.Text;
using static HomemadeSoftware.RiscV.Library.OperationBase;

namespace HomemadeSoftware.RiscV.Library
{
    public abstract class OperationBase : InstructionBase
    {
        protected bool Bit5set { get; private set; }

        static private readonly HashSet<OperationTypes> definedOperationTypes = [.. Enum.GetValues<OperationTypes>()];

        public OperationBase(byte funct3, UInt16 funct7)
        {
            ValidateAndAssign(funct3, funct7);
        }

        private void ValidateAndAssign(byte funct3, UInt16 funct7)
        {
            OperationType = (OperationTypes)funct3;
            if (!definedOperationTypes.Contains(OperationType))
            {
                throw new InvalidRv32InstructonException("Operation instruction has a funct3 value that is invalid");
            }
            
            const byte mask5 = 0b0100000;
            Bit5set = ((funct7 & mask5) == mask5);

            switch (OperationType)
            {
                case OperationTypes.AddSub:
                case OperationTypes.ShiftRight:
                    break;

                default:
                    if (Bit5set)
                    {
                        throw new InvalidRv32InstructonException("Operation instruction has a funct7 with bit 5 set that is invalid");
                    }
                    break;
            }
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
