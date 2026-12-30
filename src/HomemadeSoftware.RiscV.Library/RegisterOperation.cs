using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class RegisterOperation : BaseOperation
    {
        private readonly byte destinationRegister;
        private readonly byte sourceRegister;

        public RegisterOperation(byte destinationRegister, byte sourceRegister, byte funct3, ushort funct7) : base(funct3, funct7)
        {
            this.destinationRegister = destinationRegister;
            this.sourceRegister = sourceRegister;
        }

        /// <summary>
        /// Returs true if the ADD operation is actually a SUB.
        /// </summary>
        /// <returns></returns>
        public bool IsSubtraction()
        {
            return bit5set;
        }


    }
}
