using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class ImmediateOperationInstruction : OperationBase
    {
        private const UInt16 Bit5Mask = 0b0100000;

        private readonly byte _rd;
        private readonly byte _rs1;
        private readonly UInt32 _immediate;
        private readonly byte _shamt;
        private readonly bool _bit5Set;

        public ImmediateOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7) : base(funct3)
        {
            _rd = rd;
            _rs1 = rs1;

            _immediate = BitCopier.SetBits(_immediate, 0, 4, rs2, 0);
            _immediate = BitCopier.SetBits(_immediate, 5, 11, funct7, 0, true);

            // For the shifts, rs2 holds the shift amount and funct7[5] selects SRAI
            if (IsShift)
            {
                _shamt = rs2;
                _bit5Set = (funct7 & Bit5Mask) == Bit5Mask;
            }

            Validate(funct7);
        }

        private bool IsShift => InstructionType == OperationType.ShiftLeftLogical || InstructionType == OperationType.ShiftRight;

        private void Validate(UInt16 funct7)
        {
            switch (InstructionType)
            {
                case OperationType.ShiftLeftLogical:
                    if (funct7 != 0)
                    {
                        throw new InvalidRv32InstructonException("Shift left logical immediate requires a funct7 value of 0000000.");
                    }
                    break;

                case OperationType.ShiftRight:
                    // Only funct7[5] may be set
                    if ((funct7 & ~Bit5Mask) != 0)
                    {
                        throw new InvalidRv32InstructonException("Shift right immediate has a funct7 value with bits other than funct7[5] set.");
                    }
                    break;

                default:
                    // Only the shifts have a funct7. For the other operations these bits are part of the immediate.
                    break;
            }
        }

        public override void Execute(IVirtualMachine vm, ref IHart hart)
        {
            UInt32 result;
            switch (InstructionType)
            {
                case OperationType.AddSub:
                    if (_bit5Set)
                    {
                        result = hart.GetRegisterValue(_rs1) - _immediate;
                    }
                    else
                    {
                        result = hart.GetRegisterValue(_rs1) + _immediate;
                        hart.SetRegisterValue(_rd, result);
                    }
                    hart.SetRegisterValue(_rd, (UInt32)result);
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        public override string ToString()
        {
            // objdump writes shift amounts in hex and other immediates in signed decimal
            var operand = IsShift ? Hex(_shamt) : Signed(_immediate);
            return $"{Mnemonic()} {Register(_rd)},{Register(_rs1)},{operand}";
        }

        private string Mnemonic()
        {
            return InstructionType switch
            {
                OperationType.AddSub => "addi",
                OperationType.ShiftLeftLogical => "slli",
                OperationType.SetLessThan => "slti",
                OperationType.SetLessThanUnsigned => "sltiu",
                OperationType.XOr => "xori",
                OperationType.ShiftRight => _bit5Set ? "srai" : "srli",
                OperationType.Or => "ori",
                OperationType.And => "andi",
                _ => throw new InvalidOperationException("Immediate operation has an operation type without a mnemonic."),
            };
        }
    }
}
