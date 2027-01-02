using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class JumpAndLinkRegisterInstruction : InstructionBase
    {
        public byte Rd { get; }

        public byte Rs1 { get; }

        public UInt32 Immediate { get; }

        public JumpAndLinkRegisterInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            Rd = rd;
            Rs1 = rs1;

            UInt32 immediate = 0;
            immediate = BitCopier.SetBits(immediate, 0, 4, rs2, 0);
            immediate = BitCopier.SetBits(immediate, 5, 11, funct7, 0, true);
            Immediate = immediate;

            Validate(funct3);
        }

        private void Validate(byte funct3)
        {
            if (funct3 != 0)
            {
                throw new InvalidRv32InstructonException("Jump and link register instruction requires a funct3 value of 000.");
            }
        }
    }
}
