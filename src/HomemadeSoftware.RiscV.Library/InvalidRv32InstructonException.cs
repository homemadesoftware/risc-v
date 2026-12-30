using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Library
{
    public class InvalidRv32InstructonException : Exception
    {
        public InvalidRv32InstructonException(string message) : base(message) 
        { 
                    
        }   
    }
}
