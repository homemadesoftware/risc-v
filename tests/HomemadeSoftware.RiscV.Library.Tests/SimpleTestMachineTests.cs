using System;
using System.Buffers.Binary;
using HomemadeSoftware.RiscV.Library;
using HomemadeSoftware.RiscV.Library.VirtualMachines;
using Xunit;
using Xunit.Abstractions;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    public class SimpleTestMachineTests(ITestOutputHelper output)
    {
        private const int ImageSize = 128;

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c simple.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases simple.o
        private static readonly UInt32[] AddTwoImmediatesProgram =
        [
            0x00500093,     // addi x1,x0,5
            0x00700113,     // addi x2,x0,7
            0x002081B3,     // add x3,x1,x2
            0x00000073,     // ecall
        ];

        [Fact]
        public void Execute_AddTwoImmediatesThenEcall_StopsAtEcallWithSum()
        {
            var image = CreateImage(AddTwoImmediatesProgram);
            WriteDisassembly(image, AddTwoImmediatesProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute();

            var hart = machine.Harts[0];
            Assert.Equal(5u, hart.GetRegisterValue(1));
            Assert.Equal(7u, hart.GetRegisterValue(2));
            Assert.Equal(12u, hart.GetRegisterValue(3));
            Assert.Equal(0xCu, hart.GetProgramCounter());
        }

        #region Infrastructure

        private static byte[] CreateImage(UInt32[] program)
        {
            var image = new byte[ImageSize];

            for (int i = 0; i < program.Length; i++)
            {
                BinaryPrimitives.WriteUInt32LittleEndian(image.AsSpan(i * 4, 4), program[i]);
            }

            return image;
        }

        private void WriteDisassembly(byte[] image, int instructionCount)
        {
            for (int i = 0; i < instructionCount; i++)
            {
                var address = (UInt32)(i * 4);
                var word = BinaryPrimitives.ReadUInt32LittleEndian(image.AsSpan(i * 4, 4));
                output.WriteLine($"{address:X8}  {word:X8}  {Rv32Decoder.DecodeInstruction(word)}");
            }
        }

        #endregion
    }
}
