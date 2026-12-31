using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class SystemInstruction : InstructionBase
    {
        private const byte RequiredFunct3 = 0b000;
        private const byte RequiredRegister = 0;

        static private readonly HashSet<SystemInstructionType> definedTypes = [.. Enum.GetValues<SystemInstructionType>()];

        public SystemInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            // Bits 20-31 (funct12) select the instruction: 0 is ECALL, 1 is EBREAK
            UInt32 funct12 = 0;
            funct12 = BitCopier.SetBits(funct12, 0, 4, rs2, 0);
            funct12 = BitCopier.SetBits(funct12, 5, 11, funct7, 0);

            InstructionType = (SystemInstructionType)funct12;

            Validate(rd, rs1, funct3, funct12);
        }

        static internal void Validate(byte rd, byte rs1, byte funct3, UInt32 funct12)
        {
            if (funct3 != RequiredFunct3)
            {
                throw new InvalidRv32InstructonException("System instruction requires a funct3 value of 000.");
            }

            if (rd != RequiredRegister || rs1 != RequiredRegister)
            {
                throw new InvalidRv32InstructonException("System instruction requires rd and rs1 to be 0.");
            }

            if (!definedTypes.Contains((SystemInstructionType)funct12))
            {
                throw new InvalidRv32InstructonException("System instruction has a funct12 value that does not define ECALL or EBREAK.");
            }
        }

        public SystemInstructionType InstructionType { get; init; }

        public enum SystemInstructionType : UInt16
        {
            EnvironmentCall = 0,

            EnvironmentBreak = 1,
        }
    }
}
