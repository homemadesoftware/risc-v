using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class SectionHeaderInfo
    {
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

        
        private ElfInfo? _elf;

        private byte[]? _sectionBytes;


        public void SetElfInfo(ElfInfo elf)
        {
            _elf = elf;
        }


        public string GetName
        {
            get
            {
                var elf = EnsureElf();
                return elf.GetFromNameTable((int)SectionNameIndex);
            }
        }

        public byte[] EnsureSectionRead()
        {
            var elf = EnsureElf();
            if (_sectionBytes == null)
            {
                _sectionBytes = new byte[SectionSize];
                elf.ReadFromFile(_sectionBytes, (int)SectionOffset, (int)SectionSize);
            }
            return _sectionBytes;
        }

        private ElfInfo EnsureElf()
        {
            if (_elf == null)
            {
                throw new InvalidOperationException("Elf not set on section");
            }
            return _elf;
        }
    }
}
