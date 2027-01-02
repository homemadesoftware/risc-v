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
        private const int MaxInstructions = 128;


        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c simple.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases simple.o
        private static readonly UInt32[] AddTwoImmediatesProgram =
        [
            0x00500093,     // addi x1,x0,5
            0x00700113,     // addi x2,x0,7
            0x002081B3,     // add x3,x1,x2
            0x00000073,     // ecall
        ];

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c lui-sub.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases lui-sub.o
        private static readonly UInt32[] LoadUpperImmediateThenSubtractProgram =
        [
            0x123450B7,     // lui x1,0x12345
            0x67808093,     // addi x1,x1,1656       x1 = 0x12345678
            0x00001137,     // lui x2,0x1            x2 = 0x00001000
            0x402081B3,     // sub x3,x1,x2          x3 = 0x12344678
            0x00000073,     // ecall
        ];

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c signed.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases signed.o
        private static readonly UInt32[] SignedAndUnsignedProgram =
        [
            0xFF800093,     // addi x1,x0,-8         x1 = 0xFFFFFFF8
            0x00300113,     // addi x2,x0,3          x2 = 3
            0x0020A1B3,     // slt x3,x1,x2          -8 < 3 signed:                    x3 = 1
            0x0020B233,     // sltu x4,x1,x2         0xFFFFFFF8 < 3 unsigned is false: x4 = 0
            0x4020D2B3,     // sra x5,x1,x2          -8 >> 3 keeps the sign:           x5 = 0xFFFFFFFF
            0x0020D333,     // srl x6,x1,x2          0xFFFFFFF8 >> 3 shifts in zeros:  x6 = 0x1FFFFFFF
            0x00000073,     // ecall
        ];

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c store-load.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases store-load.o
        private static readonly UInt32[] StoreThenLoadWordProgram =
        [
            0x04000093,     // addi x1,x0,64         x1 = 64, the base address
            0x12345137,     // lui x2,0x12345
            0x67810113,     // addi x2,x2,1656       x2 = 0x12345678
            0x0020A423,     // sw x2,8(x1)           memory[72] = 0x12345678
            0x0080A183,     // lw x3,8(x1)           x3 = memory[72]
            0x00000073,     // ecall
        ];

        private const UInt32 StoreThenLoadWordAddress = 72;

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c branch-loop.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases branch-loop.o
        private static readonly UInt32[] BranchLoopProgram =
        [
            0x00000093,     // addi x1,x0,0          x1 = 0, the counter
            0x00500113,     // addi x2,x0,5          x2 = 5, the limit
            0x00108093,     // loop: addi x1,x1,1    x1 = x1 + 1
            0xFE209EE3,     // bne x1,x2,-4          back to loop while x1 != x2
            0x00000073,     // ecall
        ];

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c call-return.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases call-return.o
        private static readonly UInt32[] CallAndReturnProgram =
        [
            0x01400513,     // addi x10,x0,20        x10 = 20
            0x00C000EF,     // jal x1,12             call function at 0x10, x1 = 0x8
            0x00050593,     // addi x11,x10,0        after the return: x11 = x10
            0x00000073,     // ecall
            0x01650513,     // function: addi x10,x10,22   x10 = 42
            0x00008067,     // jalr x0,0(x1)         return to 0x8
        ];

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c auipc.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases auipc.o
        private static readonly UInt32[] AddUpperImmediateToPcProgram =
        [
            0x00500013,     // addi x0,x0,5          the write to x0 is discarded
            0x00001097,     // auipc x1,0x1          x1 = 0x4 + 0x1000     = 0x00001004
            0x00000117,     // auipc x2,0x0          x2 = 0x8 + 0          = 0x00000008
            0xFFFFF197,     // auipc x3,0xfffff      x3 = 0xC + 0xFFFFF000 = 0xFFFFF00C
            0x00000073,     // ecall
        ];

        // riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c fence.s
        // riscv-none-elf-objdump -d -M numeric,no-aliases fence.o
        private static readonly UInt32[] FenceProgram =
        [
            0x00100093,     // addi x1,x0,1
            0x0FF0000F,     // fence iorw,iorw       orders all memory and I/O accesses
            0x00200113,     // addi x2,x0,2
            0x0310000F,     // fence rw,w            orders reads and writes before later writes
            0x00000073,     // ecall
        ];

        [Fact]
        public void Execute_AddTwoImmediatesThenEcall_StopsAtEcallWithSum()
        {
            var image = CreateImage(AddTwoImmediatesProgram);
            WriteDisassembly(image, AddTwoImmediatesProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(5u, hart.GetRegisterValue(1));
            Assert.Equal(7u, hart.GetRegisterValue(2));
            Assert.Equal(12u, hart.GetRegisterValue(3));
            Assert.Equal(0xCu, hart.GetProgramCounter());
        }

        [Fact]
        public void Execute_LoadUpperImmediateThenSubtract_StopsAtEcallWithDifference()
        {
            var image = CreateImage(LoadUpperImmediateThenSubtractProgram);
            WriteDisassembly(image, LoadUpperImmediateThenSubtractProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(0x12345678u, hart.GetRegisterValue(1));
            Assert.Equal(0x00001000u, hart.GetRegisterValue(2));
            Assert.Equal(0x12344678u, hart.GetRegisterValue(3));
            Assert.Equal(0x10u, hart.GetProgramCounter());
        }

        [Fact]
        public void Execute_SignedAndUnsignedCompareAndShift_GiveDifferentResults()
        {
            var image = CreateImage(SignedAndUnsignedProgram);
            WriteDisassembly(image, SignedAndUnsignedProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(0xFFFFFFF8u, hart.GetRegisterValue(1));
            Assert.Equal(3u, hart.GetRegisterValue(2));
            Assert.Equal(1u, hart.GetRegisterValue(3));
            Assert.Equal(0u, hart.GetRegisterValue(4));
            Assert.Equal(0xFFFFFFFFu, hart.GetRegisterValue(5));
            Assert.Equal(0x1FFFFFFFu, hart.GetRegisterValue(6));
            Assert.Equal(0x18u, hart.GetProgramCounter());
        }

        [Fact]
        public void Execute_StoreWordThenLoadWord_ReadsBackStoredValue()
        {
            var image = CreateImage(StoreThenLoadWordProgram);
            WriteDisassembly(image, StoreThenLoadWordProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(0x12345678u, machine.ReadWord(StoreThenLoadWordAddress));
            Assert.Equal(0x12345678u, hart.GetRegisterValue(3));
            Assert.Equal(0x14u, hart.GetProgramCounter());
        }

        [Fact]
        public void Execute_BranchLoopCountsToFive_StopsAtEcallWithCounterAtLimit()
        {
            var image = CreateImage(BranchLoopProgram);
            WriteDisassembly(image, BranchLoopProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(5u, hart.GetRegisterValue(1));
            Assert.Equal(5u, hart.GetRegisterValue(2));
            Assert.Equal(0x10u, hart.GetProgramCounter());
        }

        [Fact]
        public void Execute_CallFunctionAndReturn_StopsAtEcallWithResult()
        {
            var image = CreateImage(CallAndReturnProgram);
            WriteDisassembly(image, CallAndReturnProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(0x8u, hart.GetRegisterValue(1));
            Assert.Equal(42u, hart.GetRegisterValue(10));
            Assert.Equal(42u, hart.GetRegisterValue(11));
            Assert.Equal(0xCu, hart.GetProgramCounter());
        }

        [Fact]
        public void Execute_AddUpperImmediateToPc_AddsImmediateToOwnAddressAndKeepsX0Zero()
        {
            var image = CreateImage(AddUpperImmediateToPcProgram);
            WriteDisassembly(image, AddUpperImmediateToPcProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(0u, hart.GetRegisterValue(0));
            Assert.Equal(0x00001004u, hart.GetRegisterValue(1));
            Assert.Equal(0x00000008u, hart.GetRegisterValue(2));
            Assert.Equal(0xFFFFF00Cu, hart.GetRegisterValue(3));
            Assert.Equal(0x10u, hart.GetProgramCounter());
        }

        [Fact]
        public void Execute_FenceBetweenInstructions_ContinuesToNextInstruction()
        {
            var image = CreateImage(FenceProgram);
            WriteDisassembly(image, FenceProgram.Length);

            var machine = new SimpleTestMachine(image, 1);
            machine.Execute(MaxInstructions);

            var hart = machine.Harts[0];
            Assert.Equal(1u, hart.GetRegisterValue(1));
            Assert.Equal(2u, hart.GetRegisterValue(2));
            Assert.Equal(0x10u, hart.GetProgramCounter());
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
