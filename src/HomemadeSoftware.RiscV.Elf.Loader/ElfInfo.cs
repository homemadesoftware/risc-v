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
            if (NameTableEntries == null)
            {
                var stringTable = SectionHeaders.Where(sh => sh.IsSectionNameTable).FirstOrDefault();
                if (stringTable == null)
                {
                    throw new InvalidOperationException("No name table found.");
                }
                NameTableEntries = ParseNameTable(stringTable);
            }

            if (stringIndex >= NameTableEntries.Count)
            {
                throw new ElfLoaderException("Invalid name table index");
            }

            return NameTableEntries[stringIndex];
            
        }

        private List<string> ParseNameTable(SectionHeaderInfo stringTable)
        {
            byte[] buffer = stringTable.EnsureSectionBytes(Path);
            List<string> recoveredStrings = new List<string>();
            List<char> currentString = new List<char>();
            for (int i = 0; i < buffer.Length; ++i)
            {
                if (i == 0)
                {
                    // first one should be null terminated blank
                    continue;
                }

                if (i == buffer.Length - 1)
                {
                    // last one too
                    continue;
                }

                currentString.Add((char)buffer[i]);

                if (buffer[i] == '\0')
                {
                    recoveredStrings.Add(new string([.. currentString]));
                    currentString.Clear();
                }

            }
            return recoveredStrings;
        }
    }
}
