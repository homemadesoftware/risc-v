using System;
using HomemadeSoftware.RiscV.Library;
using Xunit;

namespace HomemadeSoftware.RiscV.Library.Tests
{
    public class BitExtractorTests
    {
        [Theory]
        [InlineData(1, 0, 0, 1)]
        [InlineData(0, 0, 0, 0)]
        [InlineData(0b11, 0, 0, 0b1)]
        [InlineData(0b10, 0, 0, 0b0)]
        [InlineData(0b11, 0, 1, 0b11)]
        [InlineData(0b10, 0, 1, 0b10)]
        [InlineData(0b111, 0, 1, 0b11)]
        [InlineData(0b110, 0, 1, 0b10)]

        public void ExtractBits_RangeFromZero(UInt32 value, int from, int to, UInt32 expected)
        {
            var result = BitExtractor.ExtractBits(value, from, to);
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

        public void ExtractBits_RangeFromNonZero(UInt32 value, int from, int to, UInt32 expected)
        {
            var result = BitExtractor.ExtractBits(value, from, to);
            Assert.Equal(expected, result);
        }

        [Theory]
        // Set bits above the range only
        [InlineData(0b11110000, 0, 3, 0)]
        [InlineData(0xFFFFFFFF, 0, 3, 0b1111)]
        // Set bits below the range only
        [InlineData(0b00001111, 4, 7, 0)]
        [InlineData(0b11111111, 4, 7, 0b1111)]
        // Set bits on both sides of the range
        [InlineData(0b11000011, 2, 5, 0)]
        [InlineData(0xFFFFFFFF, 2, 5, 0b1111)]
        [InlineData(0b01011010, 2, 5, 0b0110)]
        [InlineData(0xFFFFFFA5, 2, 5, 0b1001)]

        public void ExtractBits_SurroundingBitsSet_ReturnsOnlyBitsInRange(UInt32 value, int from, int to, UInt32 expected)
        {
            var result = BitExtractor.ExtractBits(value, from, to);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(0xFFFFFFFF, 0, 31, 0xFFFFFFFF)]
        [InlineData(0x80000000, 0, 31, 0x80000000)]
        [InlineData(0x40830233, 0, 31, 0x40830233)]

        public void ExtractBits_WholeWord_ReturnsValueUnchanged(UInt32 value, int from, int to, UInt32 expected)
        {
            var result = BitExtractor.ExtractBits(value, from, to);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(-1, 31)]
        [InlineData(-32, 3)]

        public void RangeCheck_FromBelowZero_ThrowsArgumentOutOfRangeException(int from, int to)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => BitExtractor.ExtractBits(0xFFFFFFFF, from, to));
            Assert.Equal("from", exception.ParamName);
        }

        [Theory]
        [InlineData(0, 32)]
        [InlineData(31, 32)]
        [InlineData(3, 64)]

        public void RangeCheck_ToAboveThirtyOne_ThrowsArgumentOutOfRangeException(int from, int to)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => BitExtractor.ExtractBits(0xFFFFFFFF, from, to));
            Assert.Equal("to", exception.ParamName);
        }

        [Theory]
        [InlineData(1, 0)]
        [InlineData(5, 4)]
        [InlineData(31, 0)]

        public void ExtractBits_FromGreaterThanTo_ThrowsInvalidOperationException(int from, int to)
        {
            Assert.Throws<InvalidOperationException>(() => BitExtractor.ExtractBits(0xFFFFFFFF, from, to));
        }
    }
}
