using System;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalOperationsAcceptanceTests
    {
        [Fact]
        public void Sum_DoesNotModifySourceSignals()
        {
            var first = new SingleChannelSignal(new[] { 1f, 2f, 3f }, 100f);
            var second = new SingleChannelSignal(new[] { 4f, 5f }, 100f);
            float[] firstBefore = (float[])first.Data.Clone();
            float[] secondBefore = (float[])second.Data.Clone();

            SignalOperations.Sum(new[] { first, second });

            AssertSignal.Equal(firstBefore, first.Data);
            AssertSignal.Equal(secondBefore, second.Data);
        }
    }

    public class CircularBufferAcceptanceTests
    {
        [Fact]
        public void Add_ExactlyCapacityElements_SetsIsFull()
        {
            var buffer = new CircularBuffer<int>(4);
            buffer.Add(10);
            buffer.Add(20);
            buffer.Add(30);
            buffer.Add(40);

            Assert.Equal(4, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(new[] { 10, 20, 30, 40 }, buffer.ToArray());
        }

        [Fact]
        public void Add_ToCapacityOne_KeepsOnlyLatestElement()
        {
            var buffer = new CircularBuffer<int>(1);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            Assert.Equal(1, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(3, buffer[0]);
        }

        [Fact]
        public void Add_OneThousandElements_KeepsLastSeven()
        {
            var buffer = new CircularBuffer<int>(7);
            for (int i = 1; i <= 1000; i++)
                buffer.Add(i);

            Assert.Equal(new[] { 994, 995, 996, 997, 998, 999, 1000 }, buffer.ToArray());
        }

        [Fact]
        public void Add_TwoElementsToLargerBuffer_PreservesOrderAndCount()
        {
            var buffer = new CircularBuffer<int>(4);
            buffer.Add(11);
            buffer.Add(22);

            Assert.Equal(2, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(new[] { 11, 22 }, buffer.ToArray());
        }
    }

    public class ResamplerAcceptanceTests
    {
        [Fact]
        public void Resample_SameFrequency_PreservesSamples()
        {
            float[] values = { -2f, 0.5f, 4f, 8f };
            var signal = new SingleChannelSignal(values, 100f);

            var result = Resampler.Resample(signal, 100f);

            Assert.Equal(100f, result.Frequency);
            AssertSignal.Equal(values, result.Data, 1e-6f);
        }

        [Fact]
        public void Resample_OneSampleAndEmptySignal_PreserveValidShape()
        {
            var single = Resampler.Resample(
                new SingleChannelSignal(new[] { 7.25f }, 10f), 37f);
            var empty = Resampler.Resample(
                new SingleChannelSignal(Array.Empty<float>(), 10f), 37f);

            AssertSignal.Equal(new[] { 7.25f }, single.Data, 1e-6f);
            Assert.Equal(37f, single.Frequency);
            Assert.Empty(empty.Data);
            Assert.Equal(37f, empty.Frequency);
        }

        [Fact]
        public void Resample_NullSignal_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => Resampler.Resample(null, 1f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Resample_NonPositiveFrequency_ThrowsArgumentOutOfRangeException(float frequency)
        {
            var signal = new SingleChannelSignal(new[] { 1f, 2f }, 10f);
            Assert.Throws<ArgumentOutOfRangeException>(() => Resampler.Resample(signal, frequency));
        }
    }
}