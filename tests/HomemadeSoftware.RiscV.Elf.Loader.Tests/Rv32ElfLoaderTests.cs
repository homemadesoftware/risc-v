using System;
using System.IO;
using HomemadeSoftware.RiscV.Elf.Loader;
using Xunit;

namespace HomemadeSoftware.RiscV.Elf.Loader.Tests
{
    // TestFiles/minimal.elf is a correct RV32I executable, built from TestFiles/minimal.s with
    // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -nostdlib -s -Wl,--build-id=none minimal.s -o minimal.elf
    // Each failure test copies it, breaks one header field and loads the copy.
    public class Rv32ElfLoaderTests : IDisposable
    {
        private const int MagicOffset = 0;
        private const int TypeOffset = 16;
        private const int MachineOffset = 18;
        private const int ProgramHeaderOffsetOffset = 28;
        private const int HeaderSizeOffset = 40;
        private const int ProgramHeaderSizeOffset = 42;
        private const int ProgramHeaderCountOffset = 44;
        private const int ElfHeaderSize = 52;

        // minimal.elf has two program headers at offset 52: RISCV_ATTRIBUTES, then LOAD
        private const int AttributesProgramHeaderTypeOffset = 52;
        private const int LoadProgramHeaderTypeOffset = 84;

        private const UInt16 ET_REL = 1;
        private const UInt16 EM_X86_64 = 62;
        private const UInt32 PT_LOAD = 1;
        private const UInt32 PT_NOTE = 4;

        private const string WrongMagicNumberMessage = "Magic number at header not matched";
        private const string WrongHeaderSizeMessage = "Expected header size not found";
        private const string NotAnExecutableMessage = "Only executable files are supported";
        private const string NotRiscVMessage = "Only RISC-V is supported";
        private const string NoProgramHeaderTableMessage = "Program header must exist";
        private const string NoProgramHeadersMessage = "At least one program header must exist";
        private const string WrongProgramHeaderSizeMessage = "Program header size not expected value";
        private const string NoLoadProgramHeaderMessage = "At least one LOAD program header must exist";

        // Messages of the .NET exceptions the loader wraps: EndOfStreamException and FileNotFoundException
        private const string FileShorterThanHeaderMessage = "Unable to read beyond the end of the stream";
        private const string FileDoesNotExistMessage = "Could not find file";

        private readonly string _workingDirectory;

        public Rv32ElfLoaderTests()
        {
            _workingDirectory = Path.Combine(Path.GetTempPath(), "Rv32ElfLoaderTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_workingDirectory);
        }

        [Fact]
        public void LoadFrom_CorrectElfFile_DoesNotThrow()
        {
            var loader = new Rv32ElfLoader();

            loader.LoadFrom(MinimalElfPath);
        }

        [Fact]
        public void LoadFrom_WrongMagicNumber_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => bytes[MagicOffset] = 0x00);

            AssertLoadFails(path, WrongMagicNumberMessage);
        }

        [Fact]
        public void LoadFrom_WrongHeaderSize_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteHalf(bytes, HeaderSizeOffset, 64));

            AssertLoadFails(path, WrongHeaderSizeMessage);
        }

        [Fact]
        public void LoadFrom_NotAnExecutable_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteHalf(bytes, TypeOffset, ET_REL));

            AssertLoadFails(path, NotAnExecutableMessage);
        }

        [Fact]
        public void LoadFrom_NotRiscV_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteHalf(bytes, MachineOffset, EM_X86_64));

            AssertLoadFails(path, NotRiscVMessage);
        }

        [Fact]
        public void LoadFrom_FileShorterThanHeader_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => bytes.AsSpan(0, ElfHeaderSize - 1).ToArray());

            AssertLoadFails(path, FileShorterThanHeaderMessage);
        }

        [Fact]
        public void LoadFrom_FileDoesNotExist_ThrowsElfLoaderException()
        {
            var path = Path.Combine(_workingDirectory, "does-not-exist.elf");

            AssertLoadFails(path, FileDoesNotExistMessage);
        }

        [Fact]
        public void LoadFrom_CorrectElfFile_ReturnsOnlyLoadProgramHeaders()
        {
            var loader = new Rv32ElfLoader();

            var result = loader.LoadFrom(MinimalElfPath);

            Assert.Equal(MinimalElfPath, result.Path);
            var programHeader = Assert.Single(result.ProgramHeaders);
            Assert.Equal(ProgramHeaderType.Load, programHeader.Type);
        }

        [Fact]
        public void LoadFrom_TwoLoadProgramHeaders_ReturnsBoth()
        {
            var path = CreateBrokenCopy(bytes => WriteWord(bytes, AttributesProgramHeaderTypeOffset, PT_LOAD));
            var loader = new Rv32ElfLoader();

            var result = loader.LoadFrom(path);

            Assert.Equal(2, result.ProgramHeaders.Length);
            Assert.All(result.ProgramHeaders, programHeader => Assert.Equal(ProgramHeaderType.Load, programHeader.Type));
        }

        [Fact]
        public void LoadFrom_NoProgramHeaderTable_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteWord(bytes, ProgramHeaderOffsetOffset, 0));

            AssertLoadFails(path, NoProgramHeaderTableMessage);
        }

        [Fact]
        public void LoadFrom_NoProgramHeaders_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteHalf(bytes, ProgramHeaderCountOffset, 0));

            AssertLoadFails(path, NoProgramHeadersMessage);
        }

        [Fact]
        public void LoadFrom_WrongProgramHeaderSize_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteHalf(bytes, ProgramHeaderSizeOffset, 40));

            AssertLoadFails(path, WrongProgramHeaderSizeMessage);
        }

        [Fact]
        public void LoadFrom_ProgramHeaderTablePastEndOfFile_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteHalf(bytes, ProgramHeaderCountOffset, 20));

            AssertLoadFails(path, FileShorterThanHeaderMessage);
        }

        [Fact]
        public void LoadFrom_NoLoadProgramHeader_ThrowsElfLoaderException()
        {
            var path = CreateBrokenCopy(bytes => WriteWord(bytes, LoadProgramHeaderTypeOffset, PT_NOTE));

            AssertLoadFails(path, NoLoadProgramHeaderMessage);
        }

        public void Dispose()
        {
            Directory.Delete(_workingDirectory, recursive: true);
        }

        #region Infrastructure

        private static string MinimalElfPath => Path.Combine(AppContext.BaseDirectory, "TestFiles", "minimal.elf");

        private string CreateBrokenCopy(Action<byte[]> breakBytes)
        {
            return CreateBrokenCopy(bytes =>
            {
                breakBytes(bytes);
                return bytes;
            });
        }

        private string CreateBrokenCopy(Func<byte[], byte[]> breakBytes)
        {
            var bytes = File.ReadAllBytes(MinimalElfPath);
            var path = Path.Combine(_workingDirectory, $"{Guid.NewGuid():N}.elf");

            File.WriteAllBytes(path, breakBytes(bytes));

            return path;
        }

        private static void WriteHalf(byte[] bytes, int offset, UInt16 value)
        {
            bytes[offset] = (byte)value;
            bytes[offset + 1] = (byte)(value >> 8);
        }

        private static void WriteWord(byte[] bytes, int offset, UInt32 value)
        {
            bytes[offset] = (byte)value;
            bytes[offset + 1] = (byte)(value >> 8);
            bytes[offset + 2] = (byte)(value >> 16);
            bytes[offset + 3] = (byte)(value >> 24);
        }

        private static void AssertLoadFails(string path, string expectedMessage)
        {
            var loader = new Rv32ElfLoader();

            var exception = Assert.Throws<ElfLoaderException>(() => loader.LoadFrom(path));

            Assert.StartsWith($"Failed to load the ELF file: {Path.GetFileName(path)}.", exception.Message);
            Assert.Contains(expectedMessage, exception.Message);
        }

        #endregion
    }
}
