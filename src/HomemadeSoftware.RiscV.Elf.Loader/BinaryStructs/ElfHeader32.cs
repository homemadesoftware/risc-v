using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

using Elf32_Half = System.UInt16;
using Elf32_Word = System.UInt32;
using Elf32_Addr = System.UInt32;
using Elf32_Off = System.UInt32;


namespace HomemadeSoftware.RiscV.Elf.Loader.BinaryStructs
{

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct ElfHeader32
    {
        public const int ExpectedHeaderSize = 52;

        public UInt128 e_ident;  /* Magic number and other info */

        public Elf32_Half e_type;          /* Object file type */
        public Elf32_Half e_machine;       /* Architecture */
        public Elf32_Word e_version;       /* Object file version */
        public Elf32_Addr e_entry;     /* Entry point virtual address */
        public Elf32_Off e_phoff;      /* Program header table file offset */
        public Elf32_Off e_shoff;      /* Section header table file offset */
        public Elf32_Word e_flags;     /* Processor-specific flags */
        public Elf32_Half e_ehsize;        /* ELF header size in bytes */
        public Elf32_Half e_phentsize;     /* Program header table entry size */
        public Elf32_Half e_phnum;     /* Program header table entry count */
        public Elf32_Half e_shentsize;     /* Section header table entry size */
        public Elf32_Half e_shnum;     /* Section header table entry count */
        public Elf32_Half e_shstrndx;		/* Section header string table index */

        public ElfHeader32()
        {

        }

        public struct MagicNumbers
        {
            /* The macros under each EI_* macro are the values the byte may have.  */

            public const byte ELFMAG0 = 0x7f;       /* Magic number byte 0 */

            public const byte ELFMAG1 = (byte)'E';      /* Magic number byte 1 */

            public const byte ELFMAG2 = (byte)'L';      /* Magic number byte 2 */

            public const byte ELFMAG3 = (byte)'F';      /* Magic number byte 3 */
        }

        public struct LegalETypeValues
        {
            /* Legal values for e_type (object file type).  */

            /// <summary>
            /// We only support executable file
            /// </summary>
            public const int ET_EXEC = 2;		/* Executable file */

        }

        public struct LegalMachineValues
        {
            /* RISC-V */

            /// <summary>
            /// We only support RISC-V
            /// </summary>
            public const int EM_RISCV = 243;	/* RISC-V */

        }


    }
}
