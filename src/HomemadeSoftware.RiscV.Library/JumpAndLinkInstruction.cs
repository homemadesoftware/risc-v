using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class JumpAndLinkInstruction : InstructionBase
    {
        public byte Rd { get; }

        public UInt32 Immediate { get; }

        public JumpAndLinkInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            Rd = rd;

            UInt32 immediate = 0;
            immediate = BitCopier.SetBits(immediate, 1, 4, rs2, 1);
            immediate = BitCopier.SetBits(immediate, 5, 10, funct7, 0);
            immediate = BitCopier.SetBits(immediate, 11, 11, rs2, 0);
            immediate = BitCopier.SetBits(immediate, 12, 14, funct3, 0);
            immediate = BitCopier.SetBits(immediate, 15, 19, rs1, 0);
            immediate = BitCopier.SetBits(immediate, 20, 20, funct7, 6, true);
            Immediate = immediate;
        }
    }
}
