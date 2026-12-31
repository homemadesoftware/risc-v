using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class JumpAndLinkRegisterInstruction : InstructionBase
    {
        private const byte RequiredFunct3 = 0b000;

        private readonly byte rd;
        private readonly byte rs1;
        private readonly UInt32 immediate;


        public JumpAndLinkRegisterInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            immediate = (UInt32)BitCopier.SetBits(immediate, 0, 4, rs2, 0);
            immediate = (UInt32)BitCopier.SetBits(immediate, 5, 11, funct7, 0, true);

            Validate(funct3);
        }

        static internal void Validate(byte funct3)
        {
            if (funct3 != RequiredFunct3)
            {
                throw new InvalidRv32InstructonException("Jump and link register instruction requires a funct3 value of 000.");
            }
        }
    }
}
