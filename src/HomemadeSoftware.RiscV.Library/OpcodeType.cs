using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    internal enum OpcodeType : byte
    {
        /// <summary>
        /// LOAD
        /// </summary>
        Load = 0b0000011,

        /// <summary>
        /// MISC-MEM
        /// </summary>
        MiscellanaousMemory = 0b0001111,

        /// <summary>
        /// OP-IMM
        /// </summary>
        ImmediateOperation = 0b0010011,

        /// <summary>
        /// AUIPC
        /// </summary>
        AddUpperImmediateToPc = 0b0010111,


        /// <summary>
        /// STORE
        /// </summary>
        Store = 0b0100011,


        /// <summary>
        /// OP
        /// </summary>
        RegisterOperation = 0b0110011,


        /// <summary>
        /// LUI
        /// </summary>
        LoadUpperImmediate = 0b0110111,


        /// <summary>
        /// BRANCH
        /// </summary>
        Branch = 0b1100011,


        /// <summary>
        /// JALR
        /// </summary>
        JumpAndLinkRegister = 0b1100111,


        /// <summary>
        /// JAL
        /// </summary>
        JumpAndLink = 0b1101111,


        /// <summary>
        /// SYSTEM
        /// </summary>
        System = 0b1110011,

    }
}
