using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class ImmediateOperation : BaseOperation
    {
        private readonly byte destinationRegister;
        private readonly byte immediateValue;

        public ImmediateOperation(byte destinationRegister, byte immediateValue, byte funct3, ushort funct7) : base(funct3, funct7)
        {
            this.destinationRegister = destinationRegister;
            this.immediateValue = immediateValue;
        }
    }
}
