using HomemadeSoftware.RiscV.Elf.Loader.BinaryStructs;
using System.Runtime.InteropServices;
using static HomemadeSoftware.RiscV.Elf.Loader.BinaryStructs.Elf32ProgramHeader;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class Rv32ElfLoader
    {
        public ElfInfo LoadFrom(string path)
        {
            try
            {
                using (FileStream f = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    byte[] buffer = new byte[ElfHeader32.ExpectedHeaderSize];
                    f.ReadExactly(buffer, 0, ElfHeader32.ExpectedHeaderSize);
                    ElfHeader32 header = MemoryMarshal.Read<ElfHeader32>(buffer);
                    CheckHeader(header, path);
                    CheckHeaderSize(header, path);
                    CheckFileType(header, path);
                    CheckMachnineType(header, path);

                    ElfInfo elf = new ElfInfo()
                    {
                        Path = path,
                        EntryPointAddress = header.e_entry,
                        ProgramHeaders = LoadProgramHeaders(f, header, path),
                        SectionHeaders = LoadSectionHeaders(f, header, path)
                    };

                    elf.ProgramHeaders.ToList().ForEach(ph => ph.SetElfInfo(elf));
                    elf.SectionHeaders.ToList().ForEach(sh => sh.SetElfInfo(elf));

                    return elf;

                }
            }
            catch (Exception e)
            {
                Assert(false, path, e.Message);
                throw;
            }
        }

        private void CheckHeader(ElfHeader32 header, string path)
        {
            var headerBytes = MemoryMarshal.AsBytes<UInt128>(new ReadOnlySpan<UInt128>(ref header.e_ident));
            Assert(
                headerBytes[0] == ElfHeader32.MagicNumbers.ELFMAG0 &&
                headerBytes[1] == ElfHeader32.MagicNumbers.ELFMAG1 &&
                headerBytes[2] == ElfHeader32.MagicNumbers.ELFMAG2 &&
                headerBytes[3] == ElfHeader32.MagicNumbers.ELFMAG3, path, "Magic number at header not matched");
        }

        private void CheckHeaderSize(ElfHeader32 header, string path)
        {
            Assert(header.e_ehsize == ElfHeader32.ExpectedHeaderSize, path, "Expected header size not found");
        }

        private void CheckMachnineType(ElfHeader32 header, string path)
        {
            Assert(header.e_machine == ElfHeader32.LegalMachineValues.EM_RISCV, path, "Only RISC-V is supported");
        }

        private void CheckFileType(ElfHeader32 header, string path)
        {
            Assert(header.e_type == ElfHeader32.LegalETypeValues.ET_EXEC, path, "Only executable files are supported");
        }

        private ProgramHeaderInfo[] LoadProgramHeaders(FileStream f, ElfHeader32 header, string path)
        {
            Assert(header.e_phoff > 0, path, "Program header must exist");
            Assert(header.e_phnum > 0, path, "At least one program header must exist");
            Assert(header.e_phentsize == Elf32ProgramHeader.ExpectedProgramHeaderSize, path, "Program header size not expected value");

            List<ProgramHeaderInfo> allProgramHeaders = new List<ProgramHeaderInfo>();
            f.Seek(header.e_phoff, SeekOrigin.Begin);
            for (int i = 0; i < header.e_phnum; ++i)
            {
                byte[] buffer = new byte[Elf32ProgramHeader.ExpectedProgramHeaderSize];
                f.ReadExactly(buffer, 0, Elf32ProgramHeader.ExpectedProgramHeaderSize);
                Elf32ProgramHeader ph = MemoryMarshal.Read<Elf32ProgramHeader>(buffer);

                ProgramHeaderInfo programHeaderInfo = new()
                {
                    Type = (ProgramHeaderType)ph.p_type,
                    FileOffset = ph.p_offset,
                    VirtualAddress = ph.p_vaddr,
                    PhysicalAddress = ph.p_paddr,
                    SizeInFile = ph.p_filesz,
                    SizeInMemory = ph.p_memsz
                };
                allProgramHeaders.Add(programHeaderInfo);
            }

            Assert(allProgramHeaders.Any(ph => ph.Type == ProgramHeaderType.Load), path, "At least one LOAD program header must exist");

            return allProgramHeaders.ToArray();
        }

        private SectionHeaderInfo[] LoadSectionHeaders(FileStream f, ElfHeader32 header, string path)
        {
            Assert(header.e_shentsize == Elf32SectionHeader.ExpectedSectionHeaderSize, path, "Section header size not expected value");
            Assert(header.e_shoff > 0, path, "Section header table must exist");

            // e_shnum = 0 with a section header table means the count is too large for e_shnum and is held in
            // section 0 instead (extended section numbering). Files built by GCC never need it.
            Assert(header.e_shnum > 0, path, "Extended section numbering is not supported");

            List<SectionHeaderInfo> allSectionHeaders = new List<SectionHeaderInfo>();
            f.Seek(header.e_shoff, SeekOrigin.Begin);
            for (int i = 0; i < header.e_shnum; ++i)
            {
                byte[] buffer = new byte[Elf32SectionHeader.ExpectedSectionHeaderSize];
                f.ReadExactly(buffer, 0, Elf32SectionHeader.ExpectedSectionHeaderSize);
                Elf32SectionHeader sh = MemoryMarshal.Read<Elf32SectionHeader>(buffer);

                SectionHeaderInfo sectionHeaderInfo = new()
                {
                    SectionNameIndex = sh.sh_name,
                    SectionType = (SectionHeaderType)sh.sh_type,
                    IsSectionNameTable = header.e_shstrndx != Elf32SectionHeader.SHN_UNDEF && i == header.e_shstrndx,
                    IsWritable = (sh.sh_flags & Elf32SectionHeader.SupportedSectionFlags.SHF_WRITE) != 0,
                    IsAllocatable = (sh.sh_flags & Elf32SectionHeader.SupportedSectionFlags.SHF_ALLOC) != 0,
                    IsExecutable = (sh.sh_flags & Elf32SectionHeader.SupportedSectionFlags.SHF_EXECINSTR) != 0,
                    IsNullTerminatedStrings = (sh.sh_flags & Elf32SectionHeader.SupportedSectionFlags.SHF_STRINGS) != 0,
                    SectionAddress = sh.sh_addr,
                    SectionOffset = sh.sh_offset,
                    SectionSize = sh.sh_size,
                    SectionLink = sh.sh_link
                };

                allSectionHeaders.Add(sectionHeaderInfo);
            }

            return allSectionHeaders.ToArray();
        }



        private void Assert(bool condition, string path, string failureMessage)
        {
            if (!condition)
            {
                throw new ElfLoaderException($"Failed to load the ELF file: {Path.GetFileName(path)}. {failureMessage}");
            }
        }

    }
}
