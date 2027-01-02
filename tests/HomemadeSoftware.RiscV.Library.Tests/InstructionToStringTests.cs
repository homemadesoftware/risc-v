using System;
using HomemadeSoftware.RiscV.Library;
using Xunit;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    // Instruction words and expected text come from GCC 15.2.0 (xPack riscv-none-elf-gcc):
    //   riscv-none-elf-gcc -march=rv32i -mabi=ilp32 -c tostring.s
    //   riscv-none-elf-objdump -d -M numeric,no-aliases tostring.o
    // The tab after the mnemonic is written as a space. objdump writes branch and jump targets as absolute
    // addresses; here they are the offset (target - pc), because a decoded instruction does not know its PC.
    public class InstructionToStringTests
    {
        [Theory]
        // LUI, AUIPC
        [InlineData(0x123450B7, "lui x1,0x12345")]
        [InlineData(0x00000FB7, "lui x31,0x0")]
        [InlineData(0xFFFFF2B7, "lui x5,0xfffff")]
        [InlineData(0x12345097, "auipc x1,0x12345")]
        [InlineData(0x00000117, "auipc x2,0x0")]
        // JAL, JALR
        [InlineData(0x000000EF, "jal x1,0")]
        [InlineData(0x0010006F, "jal x0,2048")]
        [InlineData(0x004100E7, "jalr x1,4(x2)")]
        [InlineData(0x00008067, "jalr x0,0(x1)")]
        [InlineData(0x800302E7, "jalr x5,-2048(x6)")]
        // BRANCH
        [InlineData(0xFE2086E3, "beq x1,x2,-20")]
        [InlineData(0x00209463, "bne x1,x2,8")]
        [InlineData(0x8020C063, "blt x1,x2,-4096")]
        [InlineData(0x7E20DFE3, "bge x1,x2,4094")]
        [InlineData(0x0020E063, "bltu x1,x2,0")]
        [InlineData(0xFE20FFE3, "bgeu x1,x2,-2")]
        // LOAD
        [InlineData(0xFFC10083, "lb x1,-4(x2)")]
        [InlineData(0x00011083, "lh x1,0(x2)")]
        [InlineData(0x7FF12083, "lw x1,2047(x2)")]
        [InlineData(0x80014083, "lbu x1,-2048(x2)")]
        [InlineData(0x064F5F83, "lhu x31,100(x30)")]
        // STORE
        [InlineData(0xFE110E23, "sb x1,-4(x2)")]
        [InlineData(0x00111023, "sh x1,0(x2)")]
        [InlineData(0x7FFF2FA3, "sw x31,2047(x30)")]
        // OP-IMM
        [InlineData(0xFFF10093, "addi x1,x2,-1")]
        [InlineData(0x00000013, "addi x0,x0,0")]
        [InlineData(0x7FF10093, "addi x1,x2,2047")]
        [InlineData(0x80010093, "addi x1,x2,-2048")]
        [InlineData(0xFFF12093, "slti x1,x2,-1")]
        [InlineData(0xFFF13093, "sltiu x1,x2,-1")]
        [InlineData(0x0FF14093, "xori x1,x2,255")]
        [InlineData(0x00116093, "ori x1,x2,1")]
        [InlineData(0xF0017093, "andi x1,x2,-256")]
        [InlineData(0x00011093, "slli x1,x2,0x0")]
        [InlineData(0x01F11093, "slli x1,x2,0x1f")]
        [InlineData(0x00115093, "srli x1,x2,0x1")]
        [InlineData(0x41F15093, "srai x1,x2,0x1f")]
        // OP
        [InlineData(0x00830233, "add x4,x6,x8")]
        [InlineData(0x40830233, "sub x4,x6,x8")]
        [InlineData(0x00831233, "sll x4,x6,x8")]
        [InlineData(0x00832233, "slt x4,x6,x8")]
        [InlineData(0x00833233, "sltu x4,x6,x8")]
        [InlineData(0x00834233, "xor x4,x6,x8")]
        [InlineData(0x00835233, "srl x4,x6,x8")]
        [InlineData(0x40835233, "sra x4,x6,x8")]
        [InlineData(0x00836233, "or x4,x6,x8")]
        [InlineData(0x01DF7FB3, "and x31,x30,x29")]
        // MISC-MEM
        [InlineData(0x0FF0000F, "fence iorw,iorw")]
        [InlineData(0x0310000F, "fence rw,w")]
        [InlineData(0x0840000F, "fence i,o")]
        [InlineData(0x0000000F, "fence unknown,unknown")]
        // SYSTEM
        [InlineData(0x00000073, "ecall")]
        [InlineData(0x00100073, "ebreak")]
        public void ToString_DecodedInstruction_MatchesObjdump(UInt32 instruction, string expected)
        {
            var decoded = Rv32Decoder.DecodeInstruction(instruction);

            Assert.Equal(expected, decoded.ToString());
        }
    }
}
