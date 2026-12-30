using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class LoadUpperImmediateInstruction : InstructionBase
    {
        private readonly byte destinationRegister;

        private readonly UInt32 immediateValue;

        public LoadUpperImmediateInstruction(byte destinationRegister, UInt32 immediateValue)
        {
            this.destinationRegister = destinationRegister;
            this.immediateValue = immediateValue;
        }
    }
}
