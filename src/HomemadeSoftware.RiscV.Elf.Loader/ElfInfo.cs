using System;
using System.Collections.Generic;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class ElfInfo
    {
        public required string Path { get; init; }

        public required ProgramHeaderInfo[] ProgramHeaders { get; init; }

        public required SectionHeaderInfo[] SectionHeaders { get; init; }

        public List<string>? NameTableEntries { get; private set; } = null;

        internal string GetFromNameTable(int stringIndex)
        {
            var stringTable = SectionHeaders.Where(sh => sh.IsSectionNameTable).FirstOrDefault();
            if (stringTable == null)
            {
                throw new InvalidOperationException("No name table found.");
            }
            byte[] bytes = stringTable.EnsureSectionBytes(Path);
            List<char> currentString = new List<char>();
            for (int i = stringIndex; i < bytes.Length; ++i)
            {
                if (bytes[i] == '\0')
                {
                    return new string([.. currentString]);
                }
                currentString.Add((char)bytes[i]);
            }
            throw new ElfLoaderException($"Cannot find a string at index: {stringIndex}");
        }
    }
}
