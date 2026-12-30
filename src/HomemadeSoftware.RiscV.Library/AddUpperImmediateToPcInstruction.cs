using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class AddUpperImmediateToPcInstruction : InstructionBase
    {
        private readonly UInt32 immediateValue;

        public AddUpperImmediateToPcInstruction(UInt32 immediateValue)
        {
            this.immediateValue = immediateValue;
        }
    }
}
