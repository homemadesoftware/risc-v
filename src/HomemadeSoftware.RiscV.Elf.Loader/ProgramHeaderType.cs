using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public enum ProgramHeaderType : UInt32
    {
        /// <summary>
        /// Program header table entry unused
        /// </summary>
        Null = 0,

        /// <summary>
        /// Loadable program segment
        /// </summary>
        Load = 1,

        /// <summary>
        /// Dynamic linking information
        /// </summary>
        Dynamic = 2,

        /// <summary>
        /// Program interpreter
        /// </summary>
        Interp = 3,

        /// <summary>
        /// Auxiliary information
        /// </summary>
        Note = 4,

        /// <summary>
        /// Reserved
        /// </summary>
        ShLib = 5,

        /// <summary>
        /// Entry for header table itself
        /// </summary>
        Phdr = 6,

        /// <summary>
        /// Thread-local storage segment
        /// </summary>
        Tls = 7,

        /// <summary>
        /// GCC .eh_frame_hdr segment
        /// </summary>
        GnuEhFrame = 0x6474e550,

        /// <summary>
        /// Indicates stack executability
        /// </summary>
        GnuStack = 0x6474e551,

        /// <summary>
        /// Read-only after relocation
        /// </summary>
        GnuRelro = 0x6474e552,

        /// <summary>
        /// GNU property
        /// </summary>
        GnuProperty = 0x6474e553,

        /// <summary>
        /// SFrame segment
        /// </summary>
        GnuSFrame = 0x6474e554,

        /// <summary>
        /// PT_LOPROC + 3, RISC-V attributes
        /// </summary>
        RiscVAttributes = 0x70000003,
    }
}
