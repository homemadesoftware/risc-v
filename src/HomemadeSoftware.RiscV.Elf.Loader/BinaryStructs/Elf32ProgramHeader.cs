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
            public const int PT_LOAD = 1;		/* Loadable program segment */
        }

    }
}
