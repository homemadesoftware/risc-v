using HomemadeSoftware.RiscV.Elf.Loader.BinaryStructs;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using static HomemadeSoftware.RiscV.Elf.Loader.BinaryStructs.Elf32ProgramHeader;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class Rv32ElfLoader
    {
        public LoadedElfInfo LoadFrom(string path)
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

                    LoadedElfInfo elf = new LoadedElfInfo()
                    { 
                        Path = path,
                        ProgramHeaders = LoadProgramHeaders(f, header, path)
                    };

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

                if (ph.p_type == SupportedSegmentTypes.PT_LOAD)
                {
                    ProgramHeaderInfo programHeaderInfo = new()
                    {
                        Type = (ProgramHeaderType)ph.p_type
                    };
                    allProgramHeaders.Add(programHeaderInfo);
                }
            }

            Assert(allProgramHeaders.Count > 0, path, "At least one LOAD program header must exist");

            return allProgramHeaders.ToArray();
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
