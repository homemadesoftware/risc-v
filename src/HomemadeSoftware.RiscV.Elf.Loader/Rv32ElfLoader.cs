using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class Rv32ElfLoader
    {
        public void LoadFrom(string path)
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
                }
            }
            catch (Exception e)
            {
                Assert(false, path, e.Message);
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


        private void Assert(bool condition, string path, string failureMessage)
        {
            if (!condition)
            {
                throw new ElfLoaderException($"Failed to load the ELF file: {Path.GetFileName(path)}. {failureMessage}");
            }
        }

    }
}
