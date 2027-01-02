using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class SystemInstruction : InstructionBase
    {
        static private readonly HashSet<SystemInstructionType> definedTypes = [.. Enum.GetValues<SystemInstructionType>()];
        static private readonly HashSet<PrivilegedInstructionType> definedPrivilegedTypes = [.. Enum.GetValues<PrivilegedInstructionType>()];

        private readonly SystemInstructionType _instructionType;
        private readonly PrivilegedInstructionType _privilegedType;

        public SystemInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            _instructionType = (SystemInstructionType)funct3;

            // funct12[0:4] = rs2[0:4]; funct12[5:11] = funct7[0:6]. With funct3 000 it selects ECALL or EBREAK.
            UInt32 funct12 = 0;
            funct12 = BitCopier.SetBits(funct12, 0, 4, rs2, 0);
            funct12 = BitCopier.SetBits(funct12, 5, 11, funct7, 0);

            if (_instructionType == SystemInstructionType.PrivilegedInstruction)
            {
                _privilegedType = (PrivilegedInstructionType)funct12;
            }

            Validate(rd, rs1);
        }

        private void Validate(byte rd, byte rs1)
        {
            if (!definedTypes.Contains(_instructionType))
            {
                throw new InvalidRv32InstructonException("System instruction has a funct3 value that is not supported.");
            }

            switch (_instructionType)
            {
                case SystemInstructionType.PrivilegedInstruction:
                    if (!definedPrivilegedTypes.Contains(_privilegedType))
                    {
                        throw new InvalidRv32InstructonException("System instruction has a funct12 value that is not supported.");
                    }
                    if (rd != 0 || rs1 != 0)
                    {
                        throw new InvalidRv32InstructonException("System instruction requires rd and rs1 to be 0.");
                    }
                    break;
            }
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            vm.SystemCall(ref hart);
            return false;
        }

        public override string ToString()
        {
            return _privilegedType switch
            {
                PrivilegedInstructionType.EnvironmentCall => "ecall",
                PrivilegedInstructionType.EnvironmentBreak => "ebreak",
                _ => throw new InvalidOperationException("System instruction has a privileged type without a mnemonic."),
            };
        }

        public enum SystemInstructionType : byte
        {
            PrivilegedInstruction = 0b000,  // ECALL, EBREAK and MRET, selected by funct12
        }

        public enum PrivilegedInstructionType : UInt16
        {
            EnvironmentCall = 0x000,        // ECALL
            EnvironmentBreak = 0x001,       // EBREAK
        }
    }
}
