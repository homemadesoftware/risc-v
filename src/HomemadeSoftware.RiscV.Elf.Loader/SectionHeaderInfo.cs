using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class SectionHeaderInfo
    {
        public required ElfInfo? ElfInfo { get; set; }

        public required UInt32 SectionNameIndex { get; init; }

        public required bool IsSectionNameTable { get; init; }

        public required bool IsWritable { get; init; }

        public required bool IsAllocatable { get; init; }

        public required bool IsExecutable { get; init; }

        public required bool IsNullTerminatedStrings { get; init; }

        public required UInt32 SectionAddress { get; init; }

        public required UInt32 SectionOffset { get; init; }

        public required UInt32 SectionSize   { get; init; }

        public required UInt32 SectionLink { get; init; }

        public required SectionHeaderType SectionType { get; init; }

        public byte[]? SectionBytes { get; private set; }

        public string GetName
        {
            get
            {
                if (ElfInfo == null)
                {
                    throw new InvalidOperationException("Cannot get section name when ElfInfo is null");
                }
                return ElfInfo.GetFromNameTable((int)SectionNameIndex);
            }
        }

        public byte[] EnsureSectionBytes(string path)
        {
            if (SectionBytes == null)
            {
                using FileStream f = new FileStream(path, FileMode.Open, FileAccess.Read);
                f.Seek(SectionOffset, SeekOrigin.Begin);
                byte[] buffer = new byte[SectionSize];
                f.ReadAtLeast(buffer, (int)SectionSize);
                SectionBytes = buffer;
            }
            return SectionBytes;
        }
    }
}
