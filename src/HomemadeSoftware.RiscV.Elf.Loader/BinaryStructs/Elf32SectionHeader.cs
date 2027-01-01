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
    internal struct Elf32SectionHeader
    {
        public const int ExpectedSectionHeaderSize = 40;

        public const int SHN_UNDEF = 0;          /* Undefined section */

        public Elf32_Word sh_name;          /* Section name (string tbl index) */
        public Elf32_Word sh_type;          /* Section type */
        public Elf32_Word sh_flags;         /* Section flags */
        public Elf32_Addr sh_addr;          /* Section virtual addr at execution */
        public Elf32_Off sh_offset;         /* Section file offset */
        public Elf32_Word sh_size;          /* Section size in bytes */
        public Elf32_Word sh_link;          /* Link to another section */
        public Elf32_Word sh_info;          /* Additional section information */
        public Elf32_Word sh_addralign;     /* Section alignment */
        public Elf32_Word sh_entsize;       /* Entry size if section holds table */

        public struct SupportedSectionTypes
        {
            public const int SHT_NULL = 0;          /* Section header table entry unused */
            public const int SHT_PROGBITS = 1;      /* Program data */
            public const int SHT_SYMTAB = 2;        /* Symbol table */
            public const int SHT_STRTAB = 3;        /* String table */
            public const int SHT_RELA = 4;          /* Relocation entries with addends */
            public const int SHT_HASH = 5;          /* Symbol hash table */
            public const int SHT_DYNAMIC = 6;       /* Dynamic linking information */
            public const int SHT_NOTE = 7;          /* Notes */
            public const int SHT_NOBITS = 8;        /* Program space with no data (bss) */
            public const int SHT_REL = 9;           /* Relocation entries, no addends */
            public const int SHT_SHLIB = 10;        /* Reserved */
            public const int SHT_DYNSYM = 11;       /* Dynamic linker symbol table */
        }

        public struct SupportedSectionFlags
        {
            public const int SHF_WRITE = (1 << 0);       /* Writable */
            public const int SHF_ALLOC = (1 << 1);       /* Occupies memory during execution */
            public const int SHF_EXECINSTR = (1 << 2);   /* Executable */
            public const int SHF_STRINGS = (1 << 5);     /* Contains nul-terminated strings */

        }

    }
}
