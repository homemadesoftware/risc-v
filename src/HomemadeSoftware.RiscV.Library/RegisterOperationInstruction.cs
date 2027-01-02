using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class RegisterOperationInstruction : OperationBase
    {
        private readonly byte rd;
        private readonly byte rs1;
        private readonly byte rs2;

        public RegisterOperationInstruction(byte rd, byte rs1, byte rs2, byte funct3, ushort funct7) : base(funct3, funct7)
        {
            this.rd = rd;
            this.rs1 = rs1;
            this.rs2 = rs2;
        }

        /// <summary>
        /// Returs true if the ADD operation is actually a SUB.
        /// </summary>
        /// <returns></returns>
        public bool IsSubtraction()
        {
            return Bit5set;
        }


    }
}
