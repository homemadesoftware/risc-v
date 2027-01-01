using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public enum SectionHeaderType
    {
        /// <summary>
        /// Section header table entry unused
        /// </summary>
        Null = 0,

        /// <summary>
        /// Program data
        /// </summary>
        ProgBits = 1,

        /// <summary>
        /// Symbol table
        /// </summary>
        SymTab = 2,

        /// <summary>
        /// String table
        /// </summary>
        StrTab = 3,

        /// <summary>
        /// Relocation entries with addends
        /// </summary>
        Rela = 4,

        /// <summary>
        /// Symbol hash table
        /// </summary>
        Hash = 5,

        /// <summary>
        /// Dynamic linking information
        /// </summary>
        Dynamic = 6,

        /// <summary>
        /// Notes
        /// </summary>
        Note = 7,

        /// <summary>
        /// Program space with no data (bss)
        /// </summary>
        NoBits = 8,

        /// <summary>
        /// Relocation entries, no addends
        /// </summary>
        Rel = 9,

        /// <summary>
        /// Reserved
        /// </summary>
        ShLib = 10,

        /// <summary>
        /// Dynamic linker symbol table
        /// </summary>
        DynSym = 11,

        /// <summary>
        /// Array of constructors
        /// </summary>
        InitArray = 14,

        /// <summary>
        /// Array of destructors
        /// </summary>
        FiniArray = 15,

        /// <summary>
        /// Array of pre-constructors
        /// </summary>
        PreInitArray = 16,

        /// <summary>
        /// Section group
        /// </summary>
        Group = 17,

        /// <summary>
        /// Extended section indices
        /// </summary>
        SymTabShndx = 18,

        /// <summary>
        /// RELR relative relocations
        /// </summary>
        Relr = 19,

        /// <summary>
        /// RISC-V attributes (SHT_LOPROC + 3)
        /// </summary>
        RiscVAttributes = 0x70000003,
    }

}
