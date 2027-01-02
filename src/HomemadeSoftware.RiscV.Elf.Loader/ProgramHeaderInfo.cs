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


        private ElfInfo? _elf;

        private byte[]? _programHeaderBytes;

        public void SetElfInfo(ElfInfo elf)
        {
            _elf = elf;
        }

        public byte[] EnsureProgramHeaderRead()
        {
            if (Type != ProgramHeaderType.Load)
            {
                throw new ElfLoaderException("Cannot load a non-loadable program header");
            }
            var elf = EnsureElf();
            if (_programHeaderBytes == null)
            {
                _programHeaderBytes = new byte[SizeInMemory];
                elf.ReadFromFile(_programHeaderBytes, (int)FileOffset, (int)SizeInFile);
            }
            return _programHeaderBytes;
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
