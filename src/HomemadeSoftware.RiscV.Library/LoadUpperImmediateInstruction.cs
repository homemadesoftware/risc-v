using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadUpperImmediateInstruction : InstructionBase
    {
        private readonly byte rd;
        private readonly byte rs1;
        private readonly byte rs2;
        private readonly UInt32 immediate;


        public LoadUpperImmediateInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            this.rs2 = rs2;
            immediate = BitCopier.SetBits(immediate, 12, 14, funct3, 0);
            immediate = BitCopier.SetBits(immediate, 15, 19, rs1, 0);
            immediate = BitCopier.SetBits(immediate, 20, 24, rs2, 0);
            immediate = BitCopier.SetBits(immediate, 25, 31, funct7, 0);
        }

        
    }
}
