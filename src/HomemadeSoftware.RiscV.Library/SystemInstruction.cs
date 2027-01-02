using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class SystemInstruction : InstructionBase
    {
        static private readonly HashSet<SystemInstructionType> definedTypes = [.. Enum.GetValues<SystemInstructionType>()];

        static private readonly HashSet<PrivilegedInstructionType> definedPrivelegedTypes = [.. Enum.GetValues<PrivilegedInstructionType>()];

        public SystemInstructionType InstructionType { get; private set; }

        public PrivilegedInstructionType PrivilegedType { get; private set; }

        public SystemInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7)
        {
            // Bits 20-31 (funct12) select the type of privileged instruction: 0 is ECALL, 1 is EBREAK
            UInt32 funct12 = 0;
            funct12 = BitCopier.SetBits(funct12, 0, 4, rs2, 0);
            funct12 = BitCopier.SetBits(funct12, 5, 11, funct7, 0);

            ValidateAndAssign(rd, rs1, funct3, funct12);
        }

        private void ValidateAndAssign(byte rd, byte rs1, byte funct3, UInt32 funct12)
        {
            if (!definedTypes.Contains((SystemInstructionType)funct3))
            {
                throw new InvalidRv32InstructonException("PrivilegedInstruction has a funct3 value that is not currently supported");
            }

            InstructionType = (SystemInstructionType)funct3;
            switch (InstructionType)
            {
                case SystemInstructionType.PrivilegedInstruction:
                    PrivilegedType = (PrivilegedInstructionType)funct12;
                    if (!definedPrivelegedTypes.Contains(PrivilegedType))
                    {
                        throw new InvalidRv32InstructonException("PrivilegedInstruction PRIV has a funct12 value that is not currently supported");
                    }
                    if (rd != 0 || rs1 != 0)
                    {
                        throw new InvalidRv32InstructonException("PrivilegedInstruction requires rd and rs1 to be 0.");
                    }
                    break;
            }
        }



        public enum SystemInstructionType : UInt16
        {
            /// <summary>
            /// This is environment call, break and mret all in one
            /// </summary>
            PrivilegedInstruction = 0,
        }

        public enum PrivilegedInstructionType : UInt16
        {
            EnvironmentCall = 0,

            EnvironmentBreak = 1
        }
    }
}
