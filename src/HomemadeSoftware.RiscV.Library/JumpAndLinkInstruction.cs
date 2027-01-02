using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class JumpAndLinkInstruction : InstructionBase
    {
        private readonly byte _rd;
        private readonly UInt32 _immediate;

        public JumpAndLinkInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            _rd = rd;

            _immediate = BitCopier.SetBits(_immediate, 1, 4, rs2, 1);
            _immediate = BitCopier.SetBits(_immediate, 5, 10, funct7, 0);
            _immediate = BitCopier.SetBits(_immediate, 11, 11, rs2, 0);
            _immediate = BitCopier.SetBits(_immediate, 12, 14, funct3, 0);
            _immediate = BitCopier.SetBits(_immediate, 15, 19, rs1, 0);
            _immediate = BitCopier.SetBits(_immediate, 20, 20, funct7, 6, true);
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            uint currentProgramCounter = hart.GetProgramCounter();
            hart.SetRegisterValue(_rd, currentProgramCounter + 4);
            hart.SetProgramCounter((UInt32)((Int32)currentProgramCounter + (Int32)_immediate));
            return false;
        }

        public override string ToString()
        {
            return $"jal {Register(_rd)},{Signed(_immediate)}";
        }
    }
}
