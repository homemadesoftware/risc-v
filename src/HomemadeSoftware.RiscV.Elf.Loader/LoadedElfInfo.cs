using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class LoadedElfInfo
    {
        public required string Path { get; init; }

        public required ProgramHeaderInfo[] ProgramHeaders { get; init; }


        public required SectionHeaderInfo[] SectionHeaders { get; init; }
    }
}
