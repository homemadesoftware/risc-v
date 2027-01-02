using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class BranchInstruction : InstructionBase
    {
        static private readonly HashSet<BranchInstructionType> definedTypes = [.. Enum.GetValues<BranchInstructionType>()];

        private readonly BranchInstructionType _instructionType;
        private readonly byte _rs1;
        private readonly byte _rs2;
        private readonly UInt32 _immediate;

        public BranchInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            _instructionType = (BranchInstructionType)funct3;
            _rs1 = rs1;
            _rs2 = rs2;

            _immediate = BitCopier.SetBits(_immediate, 1, 4, rd, 1);
            _immediate = BitCopier.SetBits(_immediate, 5, 10, funct7, 0);
            _immediate = BitCopier.SetBits(_immediate, 11, 11, rd, 0);
            _immediate = BitCopier.SetBits(_immediate, 12, 12, funct7, 6, true);

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(_instructionType))
            {
                throw new InvalidRv32InstructonException("Branch instruction has a funct3 value that does not define a branch type.");
            }
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            var val1 = hart.GetRegisterValue(_rs1);
            var val2 = hart.GetRegisterValue(_rs2);

            bool shouldBranch;
            switch (_instructionType)
            {
                case BranchInstructionType.BranchIfNotEqual:
                    shouldBranch = val1 != val2;
                    break;

                default:
                    throw new NotImplementedException();
            }

            if (shouldBranch)
            {
                hart.SetProgramCounter((UInt32)((Int32)hart.GetProgramCounter() + (Int32)_immediate));
                return false;
            }
            return true;
        }

        public override string ToString()
        {
            return $"{Mnemonic()} {Register(_rs1)},{Register(_rs2)},{Signed(_immediate)}";
        }

        private string Mnemonic()
        {
            return _instructionType switch
            {
                BranchInstructionType.BranchIfEqual => "beq",
                BranchInstructionType.BranchIfNotEqual => "bne",
                BranchInstructionType.BranchIfLessThan => "blt",
                BranchInstructionType.BranchIfGreaterOrEqual => "bge",
                BranchInstructionType.BranchIfLessThanUnsigned => "bltu",
                BranchInstructionType.BranchIfGreaterOrEqualUnsigned => "bgeu",
                _ => throw new InvalidOperationException("Branch instruction has a branch type without a mnemonic."),
            };
        }

        public enum BranchInstructionType : byte
        {
            BranchIfEqual = 0b000,                      // BEQ
            BranchIfNotEqual = 0b001,                   // BNE
            BranchIfLessThan = 0b100,                   // BLT
            BranchIfGreaterOrEqual = 0b101,             // BGE
            BranchIfLessThanUnsigned = 0b110,           // BLTU
            BranchIfGreaterOrEqualUnsigned = 0b111,     // BGEU
        }
    }
}
