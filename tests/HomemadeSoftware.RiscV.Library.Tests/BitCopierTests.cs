using System;
using HomemadeSoftware.RiscV.Library;
using Xunit;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    public class BitCopierTests
    {
        // Copying from the source: the source range is copied into bit 0 of an empty value

        [Theory]
        [InlineData(1, 0, 0, 1)]
        [InlineData(0, 0, 0, 0)]
        [InlineData(0b11, 0, 0, 0b1)]
        [InlineData(0b10, 0, 0, 0b0)]
        [InlineData(0b11, 0, 1, 0b11)]
        [InlineData(0b10, 0, 1, 0b10)]
        [InlineData(0b111, 0, 1, 0b11)]
        [InlineData(0b110, 0, 1, 0b10)]
        public void SetBits_SourceRangeFromZero_CopiesSourceBits(UInt32 sourceValue, int takeFrom, int takeTo, UInt32 expected)
        {
            var result = BitCopier.SetBits(0, 0, takeTo - takeFrom, sourceValue, takeFrom);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0b010, 1, 1, 1)]
        [InlineData(0b000, 1, 1, 0)]
        [InlineData(0b110, 1, 1, 0b1)]
        [InlineData(0b100, 1, 1, 0b0)]
        [InlineData(0b110, 1, 2, 0b11)]
        [InlineData(0b100, 1, 2, 0b10)]
        [InlineData(0b1110, 1, 2, 0b11)]
        [InlineData(0b1100, 1, 2, 0b10)]
        public void SetBits_SourceRangeFromNonZero_CopiesSourceBits(UInt32 sourceValue, int takeFrom, int takeTo, UInt32 expected)
        {
            var result = BitCopier.SetBits(0, 0, takeTo - takeFrom, sourceValue, takeFrom);
            Assert.Equal(expected, result);
        }

        [Theory]
        // Set bits above the source range only
        [InlineData(0b11110000, 0, 3, 0)]
        [InlineData(0xFFFFFFFF, 0, 3, 0b1111)]
        // Set bits below the source range only
        [InlineData(0b00001111, 4, 7, 0)]
        [InlineData(0b11111111, 4, 7, 0b1111)]
        // Set bits on both sides of the source range
        [InlineData(0b11000011, 2, 5, 0)]
        [InlineData(0xFFFFFFFF, 2, 5, 0b1111)]
        [InlineData(0b01011010, 2, 5, 0b0110)]
        [InlineData(0xFFFFFFA5, 2, 5, 0b1001)]
        public void SetBits_SourceSurroundingBitsSet_CopiesOnlySourceRange(UInt32 sourceValue, int takeFrom, int takeTo, UInt32 expected)
        {
            var result = BitCopier.SetBits(0, 0, takeTo - takeFrom, sourceValue, takeFrom);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0xFFFFFFFF, 0xFFFFFFFF)]
        [InlineData(0x80000000, 0x80000000)]
        [InlineData(0x40830233, 0x40830233)]
        public void SetBits_WholeWord_ReturnsSourceUnchanged(UInt32 sourceValue, UInt32 expected)
        {
            var result = BitCopier.SetBits(0, 0, 31, sourceValue, 0);
            Assert.Equal(expected, result);
        }

        // Setting into the destination: the source is taken from bit 0

        [Theory]
        [InlineData(0, 0, 0, 1, 1)]
        [InlineData(0, 0, 0, 0, 0)]
        [InlineData(0b10, 0, 0, 0b1, 0b11)]
        [InlineData(0b10, 0, 0, 0b0, 0b10)]
        [InlineData(0b11, 0, 1, 0b11, 0b11)]
        [InlineData(0b10, 0, 1, 0b10, 0b10)]
        [InlineData(0b111, 0, 1, 0b11, 0b111)]
        [InlineData(0b110, 0, 1, 0b10, 0b110)]
        public void SetBits_DestinationRangeFromZero_SetsRange(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, 0);
            Assert.Equal(expected, result);
        }

        [Theory]
        // At the bottom, set bits above only
        [InlineData(0xFFFFFFFF, 0, 3, 0, 0xFFFFFFF0)]
        // In the middle, set bits on both sides
        [InlineData(0xFFFFFFFF, 4, 7, 0, 0xFFFFFF0F)]
        [InlineData(0xFFFFFFFF, 2, 5, 0b0110, 0xFFFFFFDB)]
        // At the top, set bits below only
        [InlineData(0xFFFFFFFF, 28, 31, 0, 0x0FFFFFFF)]
        public void SetBits_DestinationSurroundingBitsSet_SurroundingBitsStaySet(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, 0);
            Assert.Equal(expected, result);
        }

        [Theory]
        // At the bottom, clear bits above only
        [InlineData(0, 0, 3, 0b1111, 0x0000000F)]
        // In the middle, clear bits on both sides
        [InlineData(0, 4, 7, 0b1111, 0x000000F0)]
        [InlineData(0, 2, 5, 0b0110, 0b00011000)]
        // At the top, clear bits below only
        [InlineData(0, 28, 31, 0b1111, 0xF0000000)]
        public void SetBits_DestinationSurroundingBitsClear_SurroundingBitsStayClear(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, 0);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0b10100101, 2, 5, 0b0110, 0b10011001)]
        [InlineData(0xFFFFFF5A, 2, 5, 0b1001, 0xFFFFFF66)]
        [InlineData(0x5A5A5A5A, 24, 31, 0xC3, 0xC35A5A5A)]
        [InlineData(0x5A5A5A5A, 0, 7, 0xC3, 0x5A5A5AC3)]
        public void SetBits_DestinationMixedPattern_OnlyRangeChanges(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, 0);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0xFFFFFFFF, 4, 7, 0, 0xFFFFFF0F)]
        [InlineData(0x12345678, 8, 15, 0xAB, 0x1234AB78)]
        [InlineData(0x89ABCDEF, 0, 11, 0x123, 0x89ABC123)]
        [InlineData(0x89ABCDEF, 20, 31, 0xFED, 0xFEDBCDEF)]
        [InlineData(0xDEADBEEF, 13, 13, 0, 0xDEAD9EEF)]
        // Clearing funct7 turns SUB x4, x6, x8 into ADD x4, x6, x8
        [InlineData(0x40830233, 25, 31, 0, 0x00830233)]
        public void SetBits_DestinationRangeInWord_OnlyRangeChanges(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, 0);
            Assert.Equal(expected, result);
        }

        // Copying between non-zero positions in both values

        [Theory]
        // The four B-type immediate pieces of beq x1, x2, .-8 (0xFE208CE3)
        [InlineData(0, 1, 4, 0xFE208CE3, 8, 0x00000018)]
        [InlineData(0, 5, 10, 0xFE208CE3, 25, 0x000007E0)]
        [InlineData(0, 11, 11, 0xFE208CE3, 7, 0x00000800)]
        [InlineData(0, 12, 12, 0xFE208CE3, 31, 0x00001000)]
        [InlineData(0xFFFFFFFF, 8, 15, 0x00AB0000, 16, 0xFFFFABFF)]
        public void SetBits_SourceAndDestinationFromNonZero_CopiesRange(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, int takeFrom, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, takeFrom);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0, 0, 2, 0b101, 0, 0xFFFFFFFD)]
        public void SetBitsSigned_Simple(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, int takeFrom, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, takeFrom, signExtend: true);
            Assert.Equal(expected, result);
        }

        [Theory]
        // Sign bit clear: nothing above the range changes
        [InlineData(0x0000000F, 4, 7, 0b0110, 0, 0x0000006F)]
        // Sign bit set: bits above the range are filled, bits below it are kept
        [InlineData(0, 4, 7, 0b1000, 0, 0xFFFFFF80)]
        [InlineData(0x0000000F, 4, 7, 0b1010, 0, 0xFFFFFFAF)]
        // Last B-type piece of beq x1, x2, .-8 (0xFE208CE3): imm[12] = funct7[6] completes the offset -8
        [InlineData(0x00000FF8, 12, 12, 0xFE208CE3, 31, 0xFFFFFFF8)]
        public void SetBitsSigned_DestinationFromNonZero_FillsOnlyAboveRange(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, int takeFrom, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, takeFrom, signExtend: true);
            Assert.Equal(expected, result);
        }

        [Theory]
        // Sign bit set at bit 31: there are no bits above the range to fill
        [InlineData(0, 28, 31, 0b1000, 0, 0x80000000)]
        [InlineData(0, 24, 31, 0xC3, 0, 0xC3000000)]
        [InlineData(0x12345678, 28, 31, 0b1001, 0, 0x92345678)]
        public void SetBitsSigned_RangeEndsAtBitThirtyOne_BitsBelowRangeUnchanged(UInt32 currentValue, int setFrom, int setTo, UInt32 sourceValue, int takeFrom, UInt32 expected)
        {
            var result = BitCopier.SetBits(currentValue, setFrom, setTo, sourceValue, takeFrom, signExtend: true);
            Assert.Equal(expected, result);
        }

        // Range checks

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(-1, 31)]
        [InlineData(-32, 3)]
        public void RangeCheck_SetFromBelowZero_ThrowsArgumentOutOfRangeException(int setFrom, int setTo)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BitCopier.SetBits(0, setFrom, setTo, 0xFFFFFFFF, 0));
        }

        [Theory]
        [InlineData(0, 32)]
        [InlineData(31, 32)]
        [InlineData(3, 64)]
        public void RangeCheck_SetToAboveThirtyOne_ThrowsArgumentOutOfRangeException(int setFrom, int setTo)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BitCopier.SetBits(0, setFrom, setTo, 0xFFFFFFFF, 0));
        }

        [Theory]
        [InlineData(1, 0)]
        [InlineData(5, 4)]
        [InlineData(31, 0)]
        public void SetBits_SetFromGreaterThanSetTo_ThrowsInvalidOperationException(int setFrom, int setTo)
        {
            Assert.Throws<InvalidOperationException>(() => BitCopier.SetBits(0, setFrom, setTo, 0xFFFFFFFF, 0));
        }

        [Theory]
        [InlineData(0, 0, -1)]
        [InlineData(0, 31, -1)]
        [InlineData(0, 3, -32)]
        public void RangeCheck_TakeFromBelowZero_ThrowsArgumentOutOfRangeException(int setFrom, int setTo, int takeFrom)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BitCopier.SetBits(0, setFrom, setTo, 0xFFFFFFFF, takeFrom));
        }

        [Theory]
        [InlineData(0, 3, 29)]
        [InlineData(0, 31, 1)]
        [InlineData(4, 7, 31)]
        [InlineData(0, 0, 32)]
        public void RangeCheck_SourceRangePastBitThirtyOne_ThrowsArgumentOutOfRangeException(int setFrom, int setTo, int takeFrom)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BitCopier.SetBits(0, setFrom, setTo, 0xFFFFFFFF, takeFrom));
        }
    }
}
