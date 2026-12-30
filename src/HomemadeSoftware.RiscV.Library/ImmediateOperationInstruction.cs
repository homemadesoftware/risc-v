using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class ImmediateOperationInstruction : OperationBase
    {
        private readonly byte destinationRegister;
        private readonly byte immediateValue;

        public ImmediateOperationInstruction(byte destinationRegister, byte immediateValue, byte funct3, ushort funct7) : base(funct3, funct7)
        {
            this.destinationRegister = destinationRegister;
            this.immediateValue = immediateValue;
        }
    }
}
