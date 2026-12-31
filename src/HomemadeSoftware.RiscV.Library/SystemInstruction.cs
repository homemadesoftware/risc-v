using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class SystemInstruction : InstructionBase
    {
        public SystemInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            // Bits 20-31 (funct12) select the instruction: 0 is ECALL, 1 is EBREAK
            UInt32 funct12 = 0;
            funct12 = BitCopier.SetBits(funct12, 0, 4, rs2, 0);
            funct12 = BitCopier.SetBits(funct12, 5, 11, funct7, 0);

            InstructionType = (SystemInstructionType)funct12;
        }

        public SystemInstructionType InstructionType { get; init; }

        public enum SystemInstructionType : UInt16
        {
            EnvironmentCall = 0,

            EnvironmentBreak = 1,
        }
    }
}
