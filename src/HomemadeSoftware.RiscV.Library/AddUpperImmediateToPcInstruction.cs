using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class AddUpperImmediateToPcInstruction : InstructionBase
    {
        public byte Rd { get; }

        public UInt32 Immediate { get; }

        public AddUpperImmediateToPcInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            Rd = rd;

            UInt32 immediate = 0;
            immediate = BitCopier.SetBits(immediate, 12, 14, funct3, 0);
            immediate = BitCopier.SetBits(immediate, 15, 19, rs1, 0);
            immediate = BitCopier.SetBits(immediate, 20, 24, rs2, 0);
            immediate = BitCopier.SetBits(immediate, 25, 31, funct7, 0);
            Immediate = immediate;
        }
    }
}
