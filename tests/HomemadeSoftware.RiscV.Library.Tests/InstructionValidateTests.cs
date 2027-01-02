using System;
using System.Collections.Generic;
using System.Linq;
using HomemadeSoftware.RiscV.Library;
using Xunit;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    public class InstructionValidateTests
    {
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
