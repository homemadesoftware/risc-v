using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class JumpAndLinkRegisterInstruction : InstructionBase
    {
        private readonly byte destinationRegister;
        private readonly byte sourceRegister;
        private readonly UInt32 immediateValue;

        public JumpAndLinkRegisterInstruction(byte destinationRegister, byte sourceRegister, UInt32 immediateValue)
        {
            this.destinationRegister = destinationRegister;
            this.sourceRegister = sourceRegister;
            this.immediateValue = immediateValue;
        }
    }
}
