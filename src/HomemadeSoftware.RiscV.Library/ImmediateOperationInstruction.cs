using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class ImmediateOperationInstruction : OperationBase
    {
        private readonly byte rd;
        private readonly byte rs1;
        private readonly byte rs2;
        private readonly byte immediateValue;

        public ImmediateOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7) : base(funct3, funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            this.rs2 = rs2;
            immediateValue = (byte)BitCopier.SetBits(immediateValue, 0, 4, rs2, 0);
            immediateValue = (byte)BitCopier.SetBits(immediateValue, 5, 11, funct7, 0, true);
        }
    }
}
