using System;
using System.Collections.Generic;
using System.Text;
using static HomemadeSoftware.RiscV.Library.StoreInstruction;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadInstruction : InstructionBase
    {
        static private readonly HashSet<LoadInstructionType> definedTypes = [.. Enum.GetValues<LoadInstructionType>()];

        private readonly LoadInstructionType _instructionType;
        private readonly byte _rd;
        private readonly byte _rs1;
        private readonly UInt32 _immediate;

        public LoadInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            _instructionType = (LoadInstructionType)funct3;
            _rd = rd;
            _rs1 = rs1;

            _immediate = BitCopier.SetBits(_immediate, 0, 4, rs2, 0);
            _immediate = BitCopier.SetBits(_immediate, 5, 11, funct7, 0, true);

            Validate();
        }

        private void Validate()
        {
            if (!definedTypes.Contains(_instructionType))
            {
                throw new InvalidRv32InstructonException("Load instruction has a funct3 value that does not define a load type.");
            }
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            switch (_instructionType)
            {
                case LoadInstructionType.LoadWord:
                    UInt32 baseAddress = hart.GetRegisterValue(_rs1);
                    UInt32 address = (UInt32)(baseAddress + (Int32)_immediate);
                    var value = vm.ReadWord(address);
                    hart.SetRegisterValue(_rd, value);
                    break;

                default:
                    throw new NotImplementedException();

            }
            return true;
        }

        public override string ToString()
        {
            return $"{Mnemonic()} {Register(_rd)},{Signed(_immediate)}({Register(_rs1)})";
        }

        private string Mnemonic()
        {
            return _instructionType switch
            {
                LoadInstructionType.LoadByte => "lb",
                LoadInstructionType.LoadHalfWord => "lh",
                LoadInstructionType.LoadWord => "lw",
                LoadInstructionType.LoadByteUnsigned => "lbu",
                LoadInstructionType.LoadHalfWordUnsigned => "lhu",
                _ => throw new InvalidOperationException("Load instruction has a load type without a mnemonic."),
            };
        }

        public enum LoadInstructionType : byte
        {
            LoadByte = 0b000,               // LB
            LoadHalfWord = 0b001,           // LH
            LoadWord = 0b010,               // LW
            LoadByteUnsigned = 0b100,       // LBU
            LoadHalfWordUnsigned = 0b101,   // LHU
        }
    }
}
