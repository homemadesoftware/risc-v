using System;
using HomemadeSoftware.RiscV.Library;
using Xunit;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    // One valid and one invalid case per class, to show each constructor calls its Validate method
    public class InstructionConstructorTests
    {
        [Theory]
        [InlineData(0b000, 0b0100000, true)]    // SUB
        [InlineData(0b001, 0b0100000, false)]   // SLL with funct7 0100000
        public void RegisterOperationInstruction_Funct3AndFunct7_ValidatesInConstructor(byte funct3, UInt16 funct7, bool expectValid)
        {
            CheckConstructor(() => new RegisterOperationInstruction(4, 6, 8, funct3, funct7), expectValid);
        }

        [Theory]
        [InlineData(0b101, 0b0100000, true)]    // SRAI
        [InlineData(0b001, 0b0100000, false)]   // SLLI with funct7 0100000
        public void ImmediateOperationInstruction_Funct3AndFunct7_ValidatesInConstructor(byte funct3, UInt16 funct7, bool expectValid)
        {
            CheckConstructor(() => new ImmediateOperationInstruction(1, 2, 3, funct3, funct7), expectValid);
        }

        [Theory]
        [InlineData(0b010, true)]               // LW
        [InlineData(0b011, false)]              // LD (RV64)
        public void LoadInstruction_Funct3_ValidatesInConstructor(byte funct3, bool expectValid)
        {
            CheckConstructor(() => new LoadInstruction(1, 2, 0, funct3, 0), expectValid);
        }

        [Theory]
        [InlineData(0b010, true)]               // SW
        [InlineData(0b011, false)]              // SD (RV64)
        public void StoreInstruction_Funct3_ValidatesInConstructor(byte funct3, bool expectValid)
        {
            CheckConstructor(() => new StoreInstruction(0, 2, 1, funct3, 0), expectValid);
        }

        [Theory]
        [InlineData(0b001, true)]               // BNE
        [InlineData(0b010, false)]              // undefined
        public void BranchInstruction_Funct3_ValidatesInConstructor(byte funct3, bool expectValid)
        {
            CheckConstructor(() => new BranchInstruction(0, 1, 2, funct3, 0), expectValid);
        }

        [Theory]
        [InlineData(0b000, true)]
        [InlineData(0b001, false)]
        public void JumpAndLinkRegisterInstruction_Funct3_ValidatesInConstructor(byte funct3, bool expectValid)
        {
            CheckConstructor(() => new JumpAndLinkRegisterInstruction(1, 2, 0, funct3, 0), expectValid);
        }

        [Theory]
        [InlineData(0b000, true)]               // FENCE
        [InlineData(0b001, false)]              // FENCE.I (Zifencei)
        public void MiscellanaousMemoryInstruction_Funct3_ValidatesInConstructor(byte funct3, bool expectValid)
        {
            CheckConstructor(() => new MiscellanaousMemoryInstruction(0, 0, 0, funct3, 0), expectValid);
        }

        [Theory]
        [InlineData(0, 0, 0, 0b000, 0, true)]   // ECALL
        [InlineData(0, 0, 1, 0b000, 0, true)]   // EBREAK
        [InlineData(1, 0, 0, 0b000, 0, false)]  // ECALL with rd = 1
        [InlineData(0, 0, 0, 0b001, 0, false)]  // CSRRW (Zicsr)
        [InlineData(0, 0, 2, 0b000, 0, false)]  // funct12 = 2
        public void SystemInstruction_Fields_ValidatesInConstructor(byte rd, byte rs1, byte rs2, byte funct3, UInt16 funct7, bool expectValid)
        {
            CheckConstructor(() => new SystemInstruction(rd, rs1, rs2, funct3, funct7), expectValid);
        }

        #region Infrastructure

        private static void CheckConstructor(Func<InstructionBase> create, bool expectValid)
        {
            if (expectValid)
            {
                Assert.NotNull(create());
                return;
            }

            Assert.Throws<InvalidRv32InstructonException>(() => create());
        }

        #endregion
    }
}
