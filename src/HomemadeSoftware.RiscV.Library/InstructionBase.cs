using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public abstract class InstructionBase
    {
        // ToString() writes the instruction the way GNU objdump -M numeric,no-aliases does, with a space after the
        // mnemonic. Branch and jump targets are written as offsets, because the instruction does not know its PC.

        static protected string Register(byte register)
        {
            return $"x{register}";
        }

        static protected string Signed(UInt32 immediate)
        {
            return ((Int32)immediate).ToString();
        }

        static protected string Hex(UInt32 value)
        {
            return $"0x{value:x}";
        }

        public abstract void Execute(IVirtualMachine vm, ref IHart hart);
        
    }
}
