using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public abstract class OperationBase : InstructionBase
    {
        protected readonly bool bit5set;

        protected const byte mask5 = 0b0100000;

        protected const UInt16 Funct7Base = 0b0000000;
        protected const UInt16 Funct7Alternate = 0b0100000;

        static protected readonly HashSet<OperationTypes> definedOperationTypes = [.. Enum.GetValues<OperationTypes>()];

        public OperationBase(byte funct3, UInt16 funct7)
        {
            OperationType = (OperationTypes)funct3;
            bit5set = ((funct7 & mask5) == mask5);
        }

        public OperationTypes OperationType { get; init; }

        
        public bool IsShiftRightArithmetic()
        {
            return bit5set;
        }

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
