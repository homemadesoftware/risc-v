using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class JumpAndLinkRegisterInstruction : InstructionBase
    {
        private readonly byte _rd;
        private readonly byte _rs1;
        private readonly UInt32 _immediate;

        public JumpAndLinkRegisterInstruction(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7)
        {
            _rd = rd;
            _rs1 = rs1;

            _immediate = BitCopier.SetBits(_immediate, 0, 4, rs2, 0);
            _immediate = BitCopier.SetBits(_immediate, 5, 11, funct7, 0, true);

            Validate(funct3);
        }

        private void Validate(byte funct3)
        {
            if (funct3 != 0)
            {
                throw new InvalidRv32InstructonException("Jump and link register instruction requires a funct3 value of 000.");
            }
        }

        public override bool Execute(IVirtualMachine vm, ref IHart hart)
        {
            // Get the current address
            var currentProgramCounter = hart.GetProgramCounter();
            
            var baseAddress = hart.GetRegisterValue(_rs1);
            UInt32 targetAddress = (UInt32)((((Int32)baseAddress + (Int32)_immediate)) & ~0b1);
            hart.SetProgramCounter(targetAddress);

            // Save the return address
            hart.SetRegisterValue(_rd, currentProgramCounter + 4);
            return false;
        }

        public override string ToString()
        {
            return $"jalr {Register(_rd)},{Signed(_immediate)}({Register(_rs1)})";
        }
    }
}
