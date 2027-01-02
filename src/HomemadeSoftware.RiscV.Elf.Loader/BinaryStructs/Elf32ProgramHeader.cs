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
    internal struct Elf32ProgramHeader
    {
        public const int ExpectedProgramHeaderSize = 32;

        public Elf32_Word p_type;      /* Segment type */
        public Elf32_Off p_offset;     /* Segment file offset */
        public Elf32_Addr p_vaddr;     /* Segment virtual address */
        public Elf32_Addr p_paddr;     /* Segment physical address */
        public Elf32_Word p_filesz;    /* Segment size in file */
        public Elf32_Word p_memsz;     /* Segment size in memory */
        public Elf32_Word p_flags;     /* Segment flags */
        public Elf32_Word p_align;	   /* Segment alignment */

        public struct SupportedSegmentTypes
        {
            public const UInt32 PT_NULL = 0;                    /* Program header table entry unused */
            public const UInt32 PT_LOAD = 1;                    /* Loadable program segment */
            public const UInt32 PT_DYNAMIC = 2;                 /* Dynamic linking information */
            public const UInt32 PT_INTERP = 3;                  /* Program interpreter */
            public const UInt32 PT_NOTE = 4;                    /* Auxiliary information */
            public const UInt32 PT_SHLIB = 5;                   /* Reserved */
            public const UInt32 PT_PHDR = 6;                    /* Entry for header table itself */
            public const UInt32 PT_TLS = 7;                     /* Thread-local storage segment */
            public const UInt32 PT_GNU_EH_FRAME = 0x6474e550;   /* GCC .eh_frame_hdr segment */
            public const UInt32 PT_GNU_STACK = 0x6474e551;      /* Indicates stack executability */
            public const UInt32 PT_GNU_RELRO = 0x6474e552;      /* Read-only after relocation */
            public const UInt32 PT_GNU_PROPERTY = 0x6474e553;   /* GNU property */
            public const UInt32 PT_GNU_SFRAME = 0x6474e554;     /* SFrame segment.  */
            public const UInt32 PT_RISCV_ATTRIBUTES = 0x70000003; /* PT_LOPROC + 3, RISC-V attributes */
        }

    }
}
