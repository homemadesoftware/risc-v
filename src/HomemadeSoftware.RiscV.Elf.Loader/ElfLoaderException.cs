using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class ElfLoaderException : Exception
    {
        public ElfLoaderException(string message) : base(message) 
        { 
                    
        }   
    }
}
