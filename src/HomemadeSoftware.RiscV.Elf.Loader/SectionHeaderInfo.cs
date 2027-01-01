using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class SectionHeaderInfo
    {
        public required bool IsSectionNameTable { get; init; }

        public required bool IsWritable { get; init; }

        public required bool IsAllocatable { get; init; }

        public required bool IsExecutable { get; init; }

        public required bool IsNullTerminatedStrings { get; init; }

        public required int StringTableIndex { get; init; }

        public required UInt32 SectionAddress { get; init; }

        public required UInt32 SectionOffset { get; init; }

        public required UInt32 SectionSize   { get; init; }
        public required UInt32 SectionLink { get; init; }

        public required SectionHeaderType SectionType { get; init; }
    }
}
