using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class ProgramHeaderInfo
    {
        public required ProgramHeaderType Type {  get; init; }

        public required UInt32 FileOffset { get; init; }

        public required UInt32 SizeInFile { get; init; }

        public required UInt32 SizeInMemory { get; init; }

        public required UInt32 VirtualAddress { get; init; }

        public required UInt32 PhysicalAddress { get; init; }


    }
}
