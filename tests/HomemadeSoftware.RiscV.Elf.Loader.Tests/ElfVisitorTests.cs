using System;
using System.IO;
using HomemadeSoftware.RiscV.Elf.Loader;
using Xunit;
using Xunit.Abstractions;

namespace HomemadeSoftware.RiscV.Elf.Loader.Tests
{
    // TestFiles/visitor.elf is built from TestFiles/visitor.s with
    // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -nostdlib -Wl,--build-id=none visitor.s -o visitor.elf
    public class ElfVisitorTests(ITestOutputHelper output)
    {
        [Fact]
        public void Visit_VisitorElfFile_WritesDumpToTestOutput()
        {
            var loader = new Rv32ElfLoader();
            var loadedElfInfo = loader.LoadFrom(VisitorElfPath);

            var writer = new StringWriter();
            new ElfVisitor().Visit(writer, loadedElfInfo);

            var dump = writer.ToString();
            output.WriteLine(dump);

            Assert.NotEmpty(dump);
        }

        #region Infrastructure

        private static string VisitorElfPath => Path.Combine(AppContext.BaseDirectory, "TestFiles", "visitor.elf");

        #endregion
    }
}
