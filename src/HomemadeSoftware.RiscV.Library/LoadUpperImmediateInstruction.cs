using System;
using System.Collections.Generic;
using System.Text;
using static HomemadeSoftware.RiscV.Library.OperationBase;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadUpperImmediateInstruction : InstructionBase
    {
        private readonly byte _rd;
        private readonly UInt32 _immediate;

        public LoadUpperImmediateInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            _rd = rd;

            _immediate = BitCopier.SetBits(_immediate, 12, 14, funct3, 0);
            _immediate = BitCopier.SetBits(_immediate, 15, 19, rs1, 0);
            _immediate = BitCopier.SetBits(_immediate, 20, 24, rs2, 0);
            _immediate = BitCopier.SetBits(_immediate, 25, 31, funct7, 0);
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            hart.SetRegisterValue(_rd, _immediate);
            return true;
        }

        public override string ToString()
        {
            // objdump writes imm[12:31], the 20-bit constant, in hex
            return $"lui {Register(_rd)},{Hex(_immediate >> 12)}";
        }
    }
}
