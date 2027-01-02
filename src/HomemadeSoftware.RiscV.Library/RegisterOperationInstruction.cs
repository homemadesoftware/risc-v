using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class RegisterOperationInstruction : OperationBase
    {
        private const UInt16 Bit5Mask = 0b0100000;

        private readonly byte _rd;
        private readonly byte _rs1;
        private readonly byte _rs2;
        private readonly bool _bit5Set;

        public RegisterOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7) : base(funct3)
        {
            _rd = rd;
            _rs1 = rs1;
            _rs2 = rs2;
            _bit5Set = (funct7 & Bit5Mask) == Bit5Mask;

            Validate(funct7);
        }

        private void Validate(UInt16 funct7)
        {
            // Only funct7[5] may ever be set
            if ((funct7 & ~Bit5Mask) != 0)
            {
                throw new InvalidRv32InstructonException("Register operation has a funct7 value with bits other than funct7[5] set.");
            }

            switch (InstructionType)
            {
                case OperationType.AddSub:
                case OperationType.ShiftRight:
                    // funct7[5] selects SUB or SRA
                    break;

                default:
                    if (_bit5Set)
                    {
                        throw new InvalidRv32InstructonException("Register operation has funct7[5] set, which is only valid for SUB and SRA.");
                    }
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
                        result = hart.GetRegisterValue(_rs1) - hart.GetRegisterValue(_rs2);
                    }
                    else
                    {
                        result = hart.GetRegisterValue(_rs1) + hart.GetRegisterValue(_rs2);
                    }
                    hart.SetRegisterValue(_rd, (UInt32)result);
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        public override string ToString()
        {
            return $"{Mnemonic()} {Register(_rd)},{Register(_rs1)},{Register(_rs2)}";
        }

        private string Mnemonic()
        {
            return InstructionType switch
            {
                OperationType.AddSub => _bit5Set ? "sub" : "add",
                OperationType.ShiftLeftLogical => "sll",
                OperationType.SetLessThan => "slt",
                OperationType.SetLessThanUnsigned => "sltu",
                OperationType.XOr => "xor",
                OperationType.ShiftRight => _bit5Set ? "sra" : "srl",
                OperationType.Or => "or",
                OperationType.And => "and",
                _ => throw new InvalidOperationException("Register operation has an operation type without a mnemonic."),
            };
        }
    }
}
