using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HomemadeSoftware.RiscV.Elf.Loader
{
    public class ElfVisitor
    {
        private const string Indent = "  ";
        private const string ColumnSeparator = "  ";
        private const string NoFlags = "none";

        // Column widths. Types fit the longest enum name, addresses and offsets fit "0x" plus 8 hex digits,
        // and sizes fit the largest 32-bit value in decimal.
        private const int ProgramTypeWidth = 15;
        private const int SectionTypeWidth = 16;
        private const int HexWidth = 10;
        private const int SizeWidth = 10;
        private const int BoolWidth = 10;
        private const int SectionIndexWidth = 5;
        private const int SectionNameWidth = 20;

        public void Visit(TextWriter tw, ElfInfo loadedElfInfo)
        {
            tw.WriteLine($"ELF file: {loadedElfInfo.Path}");
            tw.WriteLine($"Entry point: {Hex(loadedElfInfo.EntryPointAddress)}");
            tw.WriteLine();

            tw.WriteLine($"Program headers: {loadedElfInfo.ProgramHeaders.Length}");
            tw.WriteLine(
                Indent +
                "Type".PadRight(ProgramTypeWidth) + ColumnSeparator +
                "Offset".PadRight(HexWidth) + ColumnSeparator +
                "VirtAddr".PadRight(HexWidth) + ColumnSeparator +
                "PhysAddr".PadRight(HexWidth) + ColumnSeparator +
                "FileSize".PadLeft(SizeWidth) + ColumnSeparator +
                "MemSize".PadLeft(SizeWidth));

            foreach (var programHeader in loadedElfInfo.ProgramHeaders)
            {
                Visit(tw, programHeader);
            }

            tw.WriteLine();

            tw.WriteLine($"Section headers: {loadedElfInfo.SectionHeaders.Length}");
            tw.WriteLine(
                Indent +
                "Index".PadLeft(SectionIndexWidth) + ColumnSeparator +
                "Name".PadRight(SectionNameWidth) + ColumnSeparator +
                "Type".PadRight(SectionTypeWidth) + ColumnSeparator +
                "Address".PadRight(HexWidth) + ColumnSeparator +
                "Offset".PadRight(HexWidth) + ColumnSeparator +
                "Size".PadLeft(SizeWidth) + ColumnSeparator +
                "Link".PadLeft(SectionIndexWidth) + ColumnSeparator +
                "NameTable".PadRight(BoolWidth) + ColumnSeparator +
                "Flags");

            for (int index = 0; index < loadedElfInfo.SectionHeaders.Length; index++)
            {
                Visit(tw, loadedElfInfo.SectionHeaders[index], index);
            }
        }

        public void Visit(TextWriter tw, ProgramHeaderInfo programHeaderInfo)
        {
            tw.WriteLine(
                Indent +
                programHeaderInfo.Type.ToString().PadRight(ProgramTypeWidth) + ColumnSeparator +
                Hex(programHeaderInfo.FileOffset) + ColumnSeparator +
                Hex(programHeaderInfo.VirtualAddress) + ColumnSeparator +
                Hex(programHeaderInfo.PhysicalAddress) + ColumnSeparator +
                programHeaderInfo.SizeInFile.ToString().PadLeft(SizeWidth) + ColumnSeparator +
                programHeaderInfo.SizeInMemory.ToString().PadLeft(SizeWidth));
        }

        public void Visit(TextWriter tw, SectionHeaderInfo sectionHeaderInfo, int index)
        {
            tw.WriteLine(
                Indent +
                index.ToString().PadLeft(SectionIndexWidth) + ColumnSeparator +
                sectionHeaderInfo.GetName.PadRight(SectionNameWidth) + ColumnSeparator +
                sectionHeaderInfo.SectionType.ToString().PadRight(SectionTypeWidth) + ColumnSeparator +
                Hex(sectionHeaderInfo.SectionAddress) + ColumnSeparator +
                Hex(sectionHeaderInfo.SectionOffset) + ColumnSeparator +
                sectionHeaderInfo.SectionSize.ToString().PadLeft(SizeWidth) + ColumnSeparator +
                sectionHeaderInfo.SectionLink.ToString().PadLeft(SectionIndexWidth) + ColumnSeparator +
                sectionHeaderInfo.IsSectionNameTable.ToString().PadRight(BoolWidth) + ColumnSeparator +
                DescribeFlags(sectionHeaderInfo));
        }

        static private string Hex(UInt32 value)
        {
            return $"0x{value:X8}";
        }

        static private string DescribeFlags(SectionHeaderInfo sectionHeaderInfo)
        {
            List<string> flags = [];

            if (sectionHeaderInfo.IsWritable) flags.Add("writable");
            if (sectionHeaderInfo.IsAllocatable) flags.Add("allocatable");
            if (sectionHeaderInfo.IsExecutable) flags.Add("executable");
            if (sectionHeaderInfo.IsNullTerminatedStrings) flags.Add("null-terminated strings");

            return flags.Count > 0 ? string.Join(", ", flags) : NoFlags;
        }
    }
}
