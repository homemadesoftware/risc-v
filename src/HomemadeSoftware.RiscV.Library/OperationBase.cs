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
