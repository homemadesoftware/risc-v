using System;
using System.Collections.Generic;
using System.Linq;
using HomemadeSoftware.RiscV.Library;
using Xunit;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    public class InstructionValidateTests
    {
        private const UInt16 Funct7Base = 0b0000000;
        private const UInt16 Funct7Alternate = 0b0100000;

        // OP: the ten RV32I register operations, as (funct3, funct7)
        private static readonly (byte Funct3, UInt16 Funct7)[] ValidRegisterOperations =
        [
            (0b000, Funct7Base),        // ADD
            (0b000, Funct7Alternate),   // SUB
            (0b001, Funct7Base),        // SLL
            (0b010, Funct7Base),        // SLT
            (0b011, Funct7Base),        // SLTU
            (0b100, Funct7Base),        // XOR
            (0b101, Funct7Base),        // SRL
            (0b101, Funct7Alternate),   // SRA
            (0b110, Funct7Base),        // OR
            (0b111, Funct7Base),        // AND
        ];

        // OP-IMM: funct3 values whose bits 25-31 are immediate bits, so any funct7 is valid
        private static readonly byte[] ImmediateOperationsWithoutFunct7 = [0b000, 0b010, 0b011, 0b100, 0b110, 0b111];

        // OP-IMM: the shifts, as (funct3, funct7)
        private static readonly (byte Funct3, UInt16 Funct7)[] ValidImmediateShifts =
        [
            (0b001, Funct7Base),        // SLLI
            (0b101, Funct7Base),        // SRLI
            (0b101, Funct7Alternate),   // SRAI
        ];

        [Fact]
        public void RegisterOperationValidate_AllFunct3AndFunct7Combinations_AcceptsOnlyRv32iOperations()
        {
            List<string> mismatches = [];

            for (byte funct3 = 0; funct3 < 8; funct3++)
            {
                for (UInt16 funct7 = 0; funct7 < 128; funct7++)
                {
                    var expectValid = ValidRegisterOperations.Contains((funct3, funct7));
                    CheckOutcome(() => RegisterOperationInstruction.Validate(funct3, funct7), expectValid, $"funct3 {funct3}, funct7 {funct7}", mismatches);
                }
            }

            Assert.Empty(mismatches);
        }

        [Fact]
        public void ImmediateOperationValidate_AllFunct3AndFunct7Combinations_ChecksFunct7OnlyForShifts()
        {
            List<string> mismatches = [];

            for (byte funct3 = 0; funct3 < 8; funct3++)
            {
                for (UInt16 funct7 = 0; funct7 < 128; funct7++)
                {
                    var expectValid = ImmediateOperationsWithoutFunct7.Contains(funct3) || ValidImmediateShifts.Contains((funct3, funct7));
                    CheckOutcome(() => ImmediateOperationInstruction.Validate(funct3, funct7), expectValid, $"funct3 {funct3}, funct7 {funct7}", mismatches);
                }
            }

            Assert.Empty(mismatches);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(255)]
        public void OperationValidate_Funct3AboveThreeBits_ThrowsInvalidRv32InstructonException(byte funct3)
        {
            Assert.Throws<InvalidRv32InstructonException>(() => RegisterOperationInstruction.Validate(funct3, Funct7Base));
            Assert.Throws<InvalidRv32InstructonException>(() => ImmediateOperationInstruction.Validate(funct3, Funct7Base));
        }

        [Fact]
        public void LoadValidate_AllFunct3Values_AcceptsOnlyLoadTypes()
        {
            // LB, LH, LW, LBU, LHU
            CheckAllFunct3Values(LoadInstruction.Validate, [0b000, 0b001, 0b010, 0b100, 0b101]);
        }

        [Fact]
        public void StoreValidate_AllFunct3Values_AcceptsOnlyStoreTypes()
        {
            // SB, SH, SW
            CheckAllFunct3Values(StoreInstruction.Validate, [0b000, 0b001, 0b010]);
        }

        [Fact]
        public void BranchValidate_AllFunct3Values_AcceptsOnlyBranchTypes()
        {
            // BEQ, BNE, BLT, BGE, BLTU, BGEU
            CheckAllFunct3Values(BranchInstruction.Validate, [0b000, 0b001, 0b100, 0b101, 0b110, 0b111]);
        }

        [Fact]
        public void JumpAndLinkRegisterValidate_AllFunct3Values_AcceptsOnlyZero()
        {
            CheckAllFunct3Values(JumpAndLinkRegisterInstruction.Validate, [0b000]);
        }

        [Fact]
        public void MiscellanaousMemoryValidate_AllFunct3Values_AcceptsOnlyFence()
        {
            // FENCE. 001 is FENCE.I (Zifencei), which is out of scope.
            CheckAllFunct3Values(MiscellanaousMemoryInstruction.Validate, [0b000]);
        }

        [Fact]
        public void SystemValidate_AllFunct12Values_AcceptsOnlyEcallAndEbreak()
        {
            List<string> mismatches = [];

            for (UInt32 funct12 = 0; funct12 < 4096; funct12++)
            {
                var expectValid = funct12 == 0 || funct12 == 1;
                CheckOutcome(() => SystemInstruction.Validate(0, 0, 0, funct12), expectValid, $"funct12 {funct12}", mismatches);
            }

            Assert.Empty(mismatches);
        }

        [Fact]
        public void SystemValidate_AllFunct3Values_AcceptsOnlyZero()
        {
            List<string> mismatches = [];

            for (int funct3 = 0; funct3 < 256; funct3++)
            {
                var value = (byte)funct3;
                CheckOutcome(() => SystemInstruction.Validate(0, 0, value, 0), value == 0, $"funct3 {value}", mismatches);
            }

            Assert.Empty(mismatches);
        }

        [Fact]
        public void SystemValidate_AllRdAndRs1Values_AcceptsOnlyZero()
        {
            List<string> mismatches = [];

            for (byte register = 0; register < 32; register++)
            {
                var value = register;
                CheckOutcome(() => SystemInstruction.Validate(value, 0, 0, 0), value == 0, $"rd {value}", mismatches);
                CheckOutcome(() => SystemInstruction.Validate(0, value, 0, 0), value == 0, $"rs1 {value}", mismatches);
            }

            Assert.Empty(mismatches);
        }

        #region Infrastructure

        private static void CheckAllFunct3Values(Action<byte> validate, byte[] validFunct3Values)
        {
            List<string> mismatches = [];

            for (int funct3 = 0; funct3 < 256; funct3++)
            {
                var value = (byte)funct3;
                CheckOutcome(() => validate(value), validFunct3Values.Contains(value), $"funct3 {value}", mismatches);
            }

            Assert.Empty(mismatches);
        }

        private static void CheckOutcome(Action validate, bool expectValid, string description, List<string> mismatches)
        {
            var exception = Record.Exception(validate);

            if (expectValid && exception != null)
            {
                mismatches.Add($"{description}: expected valid, but {exception.GetType().Name} was thrown.");
            }
            else if (!expectValid && exception is not InvalidRv32InstructonException)
            {
                mismatches.Add($"{description}: expected InvalidRv32InstructonException, but got {exception?.GetType().Name ?? "no exception"}.");
            }
        }

        #endregion
    }
}
