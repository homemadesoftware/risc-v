using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class StoreInstruction : InstructionBase
    {
        static private readonly HashSet<StoreInstructionType> definedTypes = [.. Enum.GetValues<StoreInstructionType>()];

        private readonly StoreInstructionType _instructionType;
        private readonly byte _rs1;
        private readonly byte _rs2;
        private readonly UInt32 _immediate;

        public StoreInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            _instructionType = (StoreInstructionType)funct3;
            _rs1 = rs1;
            _rs2 = rs2;

            _immediate = BitCopier.SetBits(_immediate, 0, 4, rd, 0);
            _immediate = BitCopier.SetBits(_immediate, 5, 11, funct7, 0, true);

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(_instructionType))
            {
                throw new InvalidRv32InstructonException("Store instruction has a funct3 value that does not define a store type.");
            }
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            switch (_instructionType)
            {
                case StoreInstructionType.StoreWord:
                    UInt32 baseAddress = hart.GetRegisterValue(_rs1);
                    UInt32 address = (UInt32)(baseAddress + (Int32)_immediate);
                    UInt32 value = hart.GetRegisterValue(_rs2);
                    vm.WriteWord(address, value);
                    break;

                default:
                    throw new NotImplementedException();

            }

            return true;
        }

        public override string ToString()
        {
            return $"{Mnemonic()} {Register(_rs2)},{Signed(_immediate)}({Register(_rs1)})";
        }

        private string Mnemonic()
        {
            return _instructionType switch
            {
                StoreInstructionType.StoreByte => "sb",
                StoreInstructionType.StoreHalfWord => "sh",
                StoreInstructionType.StoreWord => "sw",
                _ => throw new InvalidOperationException("Store instruction has a store type without a mnemonic."),
            };
        }

        public enum StoreInstructionType : byte
        {
            StoreByte = 0b000,              // SB
            StoreHalfWord = 0b001,          // SH
            StoreWord = 0b010,              // SW
        }
    }
}
