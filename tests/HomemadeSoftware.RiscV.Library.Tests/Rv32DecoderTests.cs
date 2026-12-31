using System;
using HomemadeSoftware.RiscV.Library;
using Xunit;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    // Instruction words were assembled with GCC 15.2.0 (xPack riscv-none-elf-gcc) and read back with objdump
    public class Rv32DecoderTests
    {
        [Theory]
        // -march=rv32i -mabi=ilp32
        [InlineData(0x123450B7, typeof(LoadUpperImmediateInstruction))]       // lui     x1, 0x12345
        [InlineData(0x12345097, typeof(AddUpperImmediateToPcInstruction))]    // auipc   x1, 0x12345
        [InlineData(0x000000EF, typeof(JumpAndLinkInstruction))]              // jal     x1, target
        [InlineData(0x004100E7, typeof(JumpAndLinkRegisterInstruction))]      // jalr    x1, 4(x2)
        [InlineData(0xFE208CE3, typeof(BranchInstruction))]                   // beq     x1, x2, target
        [InlineData(0xFE209AE3, typeof(BranchInstruction))]                   // bne     x1, x2, target
        [InlineData(0xFE20C8E3, typeof(BranchInstruction))]                   // blt     x1, x2, target
        [InlineData(0xFE20D6E3, typeof(BranchInstruction))]                   // bge     x1, x2, target
        [InlineData(0xFE20E4E3, typeof(BranchInstruction))]                   // bltu    x1, x2, target
        [InlineData(0xFE20F2E3, typeof(BranchInstruction))]                   // bgeu    x1, x2, target
        [InlineData(0xFFC10083, typeof(LoadInstruction))]                     // lb      x1, -4(x2)
        [InlineData(0xFFC11083, typeof(LoadInstruction))]                     // lh      x1, -4(x2)
        [InlineData(0xFFC12083, typeof(LoadInstruction))]                     // lw      x1, -4(x2)
        [InlineData(0xFFC14083, typeof(LoadInstruction))]                     // lbu     x1, -4(x2)
        [InlineData(0xFFC15083, typeof(LoadInstruction))]                     // lhu     x1, -4(x2)
        [InlineData(0xFE110E23, typeof(StoreInstruction))]                    // sb      x1, -4(x2)
        [InlineData(0xFE111E23, typeof(StoreInstruction))]                    // sh      x1, -4(x2)
        [InlineData(0xFE112E23, typeof(StoreInstruction))]                    // sw      x1, -4(x2)
        [InlineData(0xFFF10093, typeof(ImmediateOperationInstruction))]       // addi    x1, x2, -1
        [InlineData(0xFFF12093, typeof(ImmediateOperationInstruction))]       // slti    x1, x2, -1
        [InlineData(0xFFF13093, typeof(ImmediateOperationInstruction))]       // sltiu   x1, x2, -1
        [InlineData(0xFFF14093, typeof(ImmediateOperationInstruction))]       // xori    x1, x2, -1
        [InlineData(0xFFF16093, typeof(ImmediateOperationInstruction))]       // ori     x1, x2, -1
        [InlineData(0xFFF17093, typeof(ImmediateOperationInstruction))]       // andi    x1, x2, -1
        [InlineData(0x01F11093, typeof(ImmediateOperationInstruction))]       // slli    x1, x2, 31
        [InlineData(0x01F15093, typeof(ImmediateOperationInstruction))]       // srli    x1, x2, 31
        [InlineData(0x41F15093, typeof(ImmediateOperationInstruction))]       // srai    x1, x2, 31
        [InlineData(0x00830233, typeof(RegisterOperationInstruction))]        // add     x4, x6, x8
        [InlineData(0x40830233, typeof(RegisterOperationInstruction))]        // sub     x4, x6, x8
        [InlineData(0x00831233, typeof(RegisterOperationInstruction))]        // sll     x4, x6, x8
        [InlineData(0x00832233, typeof(RegisterOperationInstruction))]        // slt     x4, x6, x8
        [InlineData(0x00833233, typeof(RegisterOperationInstruction))]        // sltu    x4, x6, x8
        [InlineData(0x00834233, typeof(RegisterOperationInstruction))]        // xor     x4, x6, x8
        [InlineData(0x00835233, typeof(RegisterOperationInstruction))]        // srl     x4, x6, x8
        [InlineData(0x40835233, typeof(RegisterOperationInstruction))]        // sra     x4, x6, x8
        [InlineData(0x00836233, typeof(RegisterOperationInstruction))]        // or      x4, x6, x8
        [InlineData(0x00837233, typeof(RegisterOperationInstruction))]        // and     x4, x6, x8
        [InlineData(0x0FF0000F, typeof(MiscellanaousMemoryInstruction))]      // fence   iorw, iorw
        [InlineData(0x00000073, typeof(SystemInstruction))]                   // ecall
        [InlineData(0x00100073, typeof(SystemInstruction))]                   // ebreak
        public void DecodeInstruction_Rv32iInstruction_ReturnsInstructionClass(UInt32 instruction, Type expectedType)
        {
            var result = Rv32Decoder.DecodeInstruction(instruction);
            Assert.IsType(expectedType, result);
        }

        [Theory]
        // Other extensions: -march=rv32imaf_zicsr_zifencei -mabi=ilp32
        [InlineData(0x02830233)]    // mul       x4, x6, x8          (M)
        [InlineData(0x02835233)]    // divu      x4, x6, x8          (M)
        [InlineData(0x02836233)]    // rem       x4, x6, x8          (M)
        [InlineData(0x340110F3)]    // csrrw     x1, mscratch, x2    (Zicsr)
        [InlineData(0x3400E0F3)]    // csrrsi    x1, mscratch, 1     (Zicsr)
        [InlineData(0x0000100F)]    // fence.i                       (Zifencei)
        [InlineData(0x30200073)]    // mret                          (privileged)
        [InlineData(0x10500073)]    // wfi                           (privileged)
        [InlineData(0x0021A0AF)]    // amoadd.w  x1, x2, (x3)        (A, AMO opcode)
        [InlineData(0x00012087)]    // flw       f1, 0(x2)           (F, LOAD-FP opcode)
        // RV64: -march=rv64i -mabi=lp64
        [InlineData(0x00013083)]    // ld        x1, 0(x2)
        [InlineData(0x00016083)]    // lwu       x1, 0(x2)
        [InlineData(0x00113023)]    // sd        x1, 0(x2)
        [InlineData(0x0011009B)]    // addiw     x1, x2, 1           (OP-IMM-32 opcode)
        [InlineData(0x0083023B)]    // addw      x4, x6, x8          (OP-32 opcode)
        // Encodings no extension defines, built from fields with .insn
        [InlineData(0x40831233)]    // .insn r OP, 1, 0x20, x4, x6, x8      SLL with funct7 0100000
        [InlineData(0x40837233)]    // .insn r OP, 7, 0x20, x4, x6, x8      AND with funct7 0100000
        [InlineData(0x40311093)]    // .insn i OP_IMM, 1, x1, x2, 0x403     SLLI with funct7 0100000
        [InlineData(0x02315093)]    // .insn i OP_IMM, 5, x1, x2, 0x023     SRLI with funct7 0000001
        [InlineData(0x00017083)]    // .insn i LOAD, 7, x1, x2, 0           load with funct3 111
        [InlineData(0x00114023)]    // .insn s STORE, 4, x1, 0(x2)          store with funct3 100
        [InlineData(0xFC20A0E3)]    // .insn b BRANCH, 2, x1, x2, target    branch with funct3 010
        [InlineData(0xFA20BEE3)]    // .insn b BRANCH, 3, x1, x2, target    branch with funct3 011
        [InlineData(0x000110E7)]    // .insn i JALR, 1, x1, x2, 0           JALR with funct3 001
        [InlineData(0x0000200F)]    // .insn i MISC_MEM, 2, x0, x0, 0       MISC-MEM with funct3 010
        [InlineData(0x000000F3)]    // .insn i SYSTEM, 0, x1, x0, 0         ECALL with rd = 1
        [InlineData(0x00008073)]    // .insn i SYSTEM, 0, x0, x1, 0         ECALL with rs1 = 1
        [InlineData(0x00200073)]    // .insn i SYSTEM, 0, x0, x0, 2         funct12 = 2
        public void DecodeInstruction_NotRv32iInstruction_ThrowsInvalidRv32InstructonException(UInt32 instruction)
        {
            Assert.Throws<InvalidRv32InstructonException>(() => Rv32Decoder.DecodeInstruction(instruction));
        }

        [Theory]
        // Compressed (16-bit) instructions read as the low half of a word: -march=rv32ic -mabi=ilp32
        [InlineData(0x00000001)]    // c.nop
        [InlineData(0x00000085)]    // c.addi    x1, 1
        [InlineData(0x00004080)]    // c.lw      x8, 0(x9)
        // Low 32 bits of a 48-bit instruction (bits 2-4 = 111): .insn 6, 0x00000000001f
        [InlineData(0x0000001F)]
        public void DecodeInstruction_Not32BitInstruction_ThrowsInvalidRv32InstructonException(UInt32 instruction)
        {
            Assert.Throws<InvalidRv32InstructonException>(() => Rv32Decoder.DecodeInstruction(instruction));
        }
    }
}
