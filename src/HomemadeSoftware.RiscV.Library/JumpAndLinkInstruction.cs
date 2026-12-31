using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class JumpAndLinkInstruction : InstructionBase
    {
        private readonly byte rd;
        private readonly UInt32 immediate;


        public JumpAndLinkInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            this.rd = rd;
            immediate = (UInt32)BitCopier.SetBits(immediate, 1, 4, rs2, 1);
            immediate = (UInt32)BitCopier.SetBits(immediate, 5, 10, funct7, 0);
            immediate = (UInt32)BitCopier.SetBits(immediate, 11, 11, rs2, 0);
            immediate = (UInt32)BitCopier.SetBits(immediate, 12, 14, funct3, 0);
            immediate = (UInt32)BitCopier.SetBits(immediate, 15, 19, rs1, 0);
            immediate = (UInt32)BitCopier.SetBits(immediate, 20, 20, funct7, 6, true);
        }
    }
}
