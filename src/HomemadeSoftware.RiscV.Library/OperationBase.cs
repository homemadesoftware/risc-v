using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public abstract class OperationBase : InstructionBase
    {
        static private readonly HashSet<OperationType> definedTypes = [.. Enum.GetValues<OperationType>()];

        protected OperationType InstructionType { get; }

        protected OperationBase(byte funct3)
        {
            InstructionType = (OperationType)funct3;

            Validate();
        }

        private void Validate()
        {
            // funct7 rules differ between OP and OP-IMM, so each derived class validates funct7 itself
            if (!definedTypes.Contains(InstructionType))
            {
                throw new InvalidRv32InstructonException("Operation instruction has a funct3 value that does not define an operation type.");
            }
        }

        protected UInt32 Compute(UInt32 op1, UInt32 op2, bool bit5Set, bool isImmediate, byte shamt)
        {
            const byte shiftMask = 0x1f;
            int finalShiftAmount = isImmediate ? (int)(shamt & shiftMask) : (int)op2 & shiftMask;

            switch (InstructionType)
            {
                case OperationType.AddSub:
                    return (isImmediate || !bit5Set) ? (op1 + op2) : (op1 - op2);

                case OperationType.ShiftLeftLogical:
                    // SLL (Shift Left Logical)
                    return op1 << finalShiftAmount;

                case OperationType.SetLessThan:
                    return ((Int32)op1 < (Int32)op2) ? 1U : 0U;

                case OperationType.SetLessThanUnsigned:
                    return (op1 < op2) ? 1U : 0U;

                case OperationType.XOr:
                    return op1 ^ op2;

                case OperationType.Or:
                    return op1 | op2;

                case OperationType.And:
                    return op1 & op2;

                case OperationType.ShiftRight:
                    if (!bit5Set)
                    {
                        // SRL (Shift Right Logical)
                        return op1 >> finalShiftAmount;
                    }
                    else
                    {
                        // SRA (Shift Right Arithmetic)
                        return (UInt32)((Int32)op1 >> finalShiftAmount);
                    }

                default:
                    throw new InvalidOperationException("Operation instruction has an operation type that cannot be computed.");
            }
        }

        public enum OperationType : byte
        {
            AddSub = 0b000,                 // ADD/SUB, ADDI
            ShiftLeftLogical = 0b001,       // SLL, SLLI
            SetLessThan = 0b010,            // SLT, SLTI
            SetLessThanUnsigned = 0b011,    // SLTU, SLTIU
            XOr = 0b100,                    // XOR, XORI
            ShiftRight = 0b101,             // SRL/SRA, SRLI/SRAI
            Or = 0b110,                     // OR, ORI
            And = 0b111,                    // AND, ANDI
        }
    }
}
