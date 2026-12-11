using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalTests
    {
        [Fact]
        public void Constructor_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data", () => new SingleChannelSignal(null, 100f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_InvalidFrequency_ThrowsArgumentOutOfRangeException(float frequency)
        {
            Assert.Throws<ArgumentOutOfRangeException>("frequency", () => new SingleChannelSignal(new[] { 1f }, frequency));
        }
    }

    public class OfflineFilterTests
    {
        [Fact]
        public void Filter_ConstantSignal_ReturnsSameConstant()
        {
            float[] data = { 5, 5, 5, 5, 5 };
            float[] result = OfflineFilter.Filter(data, 3);
            AssertSignal.Equal(new[] { 5f, 5f, 5f, 5f, 5f }, result, 1e-5f);
        }

        [Fact]
        public void Filter_RampSignalWindow3_ReturnsExpectedEdgesAndMiddle()
        {
            float[] data = { 1, 2, 3, 4, 5 };
            float[] result = OfflineFilter.Filter(data, 3);
            AssertSignal.Equal(new[] { 4f / 3f, 2f, 3f, 4f, 14f / 3f }, result, 1e-5f);
        }

        [Fact]
        public void Filter_ImpulseWindow3_ReturnsExpectedValues()
        {
            float[] data = { 0, 0, 0, 1, 0, 0, 0 };
            float[] result = OfflineFilter.Filter(data, 3);
            AssertSignal.Equal(new[] { 0f, 0f, 1f / 3f, 1f / 3f, 1f / 3f, 0f, 0f }, result, 1e-5f);
        }

        [Fact]
        public void Filter_WindowSize1_ReturnsNewArrayWithSameValues()
        {
            float[] data = { 1, 2, 3 };
            float[] result = OfflineFilter.Filter(data, 1);
            Assert.NotSame(data, result);
            AssertSignal.Equal(data, result, 1e-5f);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(4)]
        public void Filter_InvalidWindowSize_ThrowsArgumentOutOfRange(int windowSize)
        {
            float[] data = { 1, 2, 3 };
            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => OfflineFilter.Filter(data, windowSize));
        }

        [Fact]
        public void Filter_NullData_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>("data", () => OfflineFilter.Filter(null, 3));
        }

        [Fact]
        public void Filter_EmptyArray_ReturnsEmptyArray()
        {
            float[] result = OfflineFilter.Filter(Array.Empty<float>(), 3);
            Assert.Empty(result);
        }

        [Fact]
        public void Filter_DoesNotMutateInputArray()
        {
            float[] data = { 10, 20, 30, 40 };
            float[] copy = (float[])data.Clone();
            OfflineFilter.Filter(data, 3);
            AssertSignal.Equal(copy, data, 1e-6f);
        }
    }

    public class OnlineFilterTests
    {
        [Fact]
        public void Filter_SingleCallWindow3_ReturnsExpected()
        {
            var filter = new OnlineFilter(3);
            float[] result = filter.Filter(new[] { 1f, 2f, 3f, 4f, 5f });
            AssertSignal.Equal(new[] { 1f, 4f / 3f, 2f, 3f, 4f }, result, 1e-5f);
        }

        [Fact]
        public void Filter_TwoChunks_MatchesSingleCall()
        {
            var filter = new OnlineFilter(3);
            var combined = new List<float>();
            combined.AddRange(filter.Filter(new[] { 1f, 2f }));
            combined.AddRange(filter.Filter(new[] { 3f, 4f, 5f }));
            AssertSignal.Equal(new[] { 1f, 4f / 3f, 2f, 3f, 4f }, combined.ToArray(), 1e-5f);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        [InlineData(1000)]
        public void Filter_RandomSignalChunked_IndependentOfChunkSize(int chunkSize)
        {
            var rng = new Random(42);
            float[] signal = new float[1000];
            for (int i = 0; i < signal.Length; i++)
                signal[i] = (float)(rng.NextDouble() * 10.0 - 5.0);

            var singleFilter = new OnlineFilter(7);
            float[] expected = singleFilter.Filter(signal);

            var chunkedFilter = new OnlineFilter(7);
            var actual = new List<float>(signal.Length);
            for (int i = 0; i < signal.Length; i += chunkSize)
            {
                int len = Math.Min(chunkSize, signal.Length - i);
                float[] part = new float[len];
                Array.Copy(signal, i, part, 0, len);
                actual.AddRange(chunkedFilter.Filter(part));
            }

            AssertSignal.Equal(expected, actual.ToArray(), 1e-5f);
        }

        [Fact]
        public void Filter_RandomSignalWindow7_MatchesOfflineWithDelay3()
        {
            var rng = new Random(42);
            float[] signal = new float[1000];
            for (int i = 0; i < signal.Length; i++)
                signal[i] = (float)(rng.NextDouble() * 10.0 - 5.0);

            float[] offline = OfflineFilter.Filter(signal, 7);
            float[] online = new OnlineFilter(7).Filter(signal);

            for (int i = 3; i < signal.Length; i++)
            {
                Assert.Equal(offline[i - 3], online[i], 1e-5f);
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidWindowSize_Throws(int windowSize)
        {
            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => new OnlineFilter(windowSize));
        }

        [Fact]
        public void Reset_StartsFreshSignal_MatchesNewFilter()
        {
            var filter = new OnlineFilter(3);
            filter.Filter(new[] { 100f, 200f, 300f });
            filter.Reset();

            float[] afterReset = filter.Filter(new[] { 1f, 2f, 3f });
            float[] fresh = new OnlineFilter(3).Filter(new[] { 1f, 2f, 3f });
            AssertSignal.Equal(fresh, afterReset, 1e-5f);
        }

        [Fact]
        public void Filter_WindowSize1_ReturnsInput()
        {
            float[] data = { 2.5f, -3.5f, 8f };
            float[] result = new OnlineFilter(1).Filter(data);
            AssertSignal.Equal(data, result, 1e-5f);
        }

        [Fact]
        public void Filter_200000Samples_MatchesReferenceWithinTolerance()
        {
            var rng = new Random(42);
            const int length = 200_000;
            const int window = 7;
            float[] signal = new float[length];
            for (int i = 0; i < length; i++)
                signal[i] = (float)(900.0 + rng.NextDouble() * 200.0);

            float[] actual = new OnlineFilter(window).Filter(signal);
            float[] expected = new float[length];

            for (int i = 0; i < length; i++)
            {
                double sum = 0.0;
                for (int k = 0; k < window; k++)
                {
                    int idx = i - (window - 1) + k;
                    sum += idx < 0 ? signal[0] : signal[idx];
                }
                expected[i] = (float)(sum / window);
            }

            AssertSignal.Equal(expected, actual, 1e-3f);
        }
    }

    public class SignalFileTests : IDisposable
    {
        private readonly string _filePath;

        public SignalFileTests()
        {
            _filePath = Path.GetTempFileName();
        }

        public void Dispose()
        {
            if (File.Exists(_filePath))
                File.Delete(_filePath);
        }

        [Fact]
        public void WriteAndRead_RoundTrip_PreservesFrequencyAndValues()
        {
            var original = new SingleChannelSignal(new[] { 0.5f, -1.25f, 3f, 0.1f }, 250f);
            SingleChannelSignalWriter.Write(original, _filePath);
            SingleChannelSignal loaded = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(original.Frequency, loaded.Frequency, 1e-5f);
            AssertSignal.Equal(original.Data, loaded.Data, 1e-5f);
        }

        [Fact]
        public void Write_UnderRussianCulture_UsesInvariantDotFormat()
        {
            var signal = new SingleChannelSignal(new[] { 0.5f, -1.25f, 3f }, 250f);
            CultureInfo prev = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
            try
            {
                SingleChannelSignalWriter.Write(signal, _filePath);
                string[] lines = File.ReadAllLines(_filePath);
                Assert.Equal(new[] { "250", "0.5", "-1.25", "3" }, lines);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = prev;
            }
        }

        [Fact]
        public void Read_UnderRussianCulture_ParsesInvariantDotFormat()
        {
            File.WriteAllLines(_filePath, new[] { "100", "0.5", "-1.5" });
            CultureInfo prev = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
            try
            {
                SingleChannelSignal signal = SingleChannelSignalReader.Read(_filePath);
                Assert.Equal(100f, signal.Frequency, 1e-5f);
                AssertSignal.Equal(new[] { 0.5f, -1.5f }, signal.Data, 1e-5f);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = prev;
            }
        }

        [Fact]
        public void Read_HeaderOnly_ReturnsEmptyData()
        {
            File.WriteAllLines(_filePath, new[] { "50" });
            SingleChannelSignal signal = SingleChannelSignalReader.Read(_filePath);
            Assert.Equal(50f, signal.Frequency, 1e-5f);
            Assert.Empty(signal.Data);
        }

        public static IEnumerable<object[]> InvalidFileContents
        {
            get
            {
                yield return new object[] { Array.Empty<string>() };
                yield return new object[] { new[] { "100", "abc" } };
                yield return new object[] { new[] { "0", "1.0" } };
            }
        }

        [Theory]
        [MemberData(nameof(InvalidFileContents))]
        public void Read_InvalidFileContent_ThrowsInvalidDataException(string[] lines)
        {
            File.WriteAllLines(_filePath, lines);
            Assert.Throws<InvalidDataException>(() => SingleChannelSignalReader.Read(_filePath));
        }
    }

    public class SignalOperationsTests
    {
        [Fact]
        public void Sum_DifferentLengths_PadsWithZeros()
        {
            var s1 = new SingleChannelSignal(new[] { 1f, 2f, 3f }, 100f);
            var s2 = new SingleChannelSignal(new[] { 10f, 20f }, 100f);
            var res = SignalOperations.Sum(new[] { s1, s2 });
            Assert.Equal(100f, res.Frequency);
            AssertSignal.Equal(new[] { 11f, 22f, 3f }, res.Data, 1e-5f);
        }

        [Fact]
        public void Concat_JoinsSignalsInOrder()
        {
            var s1 = new SingleChannelSignal(new[] { 1f, 2f }, 100f);
            var s2 = new SingleChannelSignal(new[] { 3f }, 100f);
            var res = SignalOperations.Concat(new[] { s1, s2 });
            AssertSignal.Equal(new[] { 1f, 2f, 3f }, res.Data, 1e-5f);
        }

        [Fact]
        public void Operations_MismatchedFrequency_ThrowsArgumentException()
        {
            var s1 = new SingleChannelSignal(new[] { 1f }, 100f);
            var s2 = new SingleChannelSignal(new[] { 2f }, 200f);
            Assert.Throws<ArgumentException>(() => SignalOperations.Sum(new[] { s1, s2 }));
            Assert.Throws<ArgumentException>(() => SignalOperations.Concat(new[] { s1, s2 }));
        }

        [Fact]
        public void Operations_InvalidLists_ThrowExpectedExceptions()
        {
            Assert.Throws<ArgumentNullException>(() => SignalOperations.Sum(null));
            Assert.Throws<ArgumentException>(() => SignalOperations.Sum(Array.Empty<SingleChannelSignal>()));
            Assert.Throws<ArgumentNullException>(() => SignalOperations.Sum(new SingleChannelSignal[] { null }));
        }
    }

    public class CircularBufferTests
    {
        [Fact]
        public void Add_BeyondCapacity_OldestElementsAreDropped()
        {
            var buffer = new CircularBuffer<int>(3);
            for (int i = 1; i <= 5; i++)
                buffer.Add(i);

            Assert.Equal(3, buffer.Count);
            Assert.Equal(new[] { 3, 4, 5 }, buffer.ToArray());
            Assert.Equal(3, buffer[0]);
            Assert.Equal(5, buffer[2]);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        public void Indexer_OutOfRange_Throws(int index)
        {
            var buffer = new CircularBuffer<int>(5);
            buffer.Add(10);
            buffer.Add(20);
            Assert.Throws<ArgumentOutOfRangeException>("index", () => { var _ = buffer[index]; });
        }

        [Fact]
        public void NewBuffer_Capacity4_InitialStateEmpty()
        {
            var buffer = new CircularBuffer<int>(4);
            Assert.Equal(4, buffer.Capacity);
            Assert.Equal(0, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Empty(buffer.ToArray());
        }

        [Fact]
        public void Clear_AfterOverflowAndAddOne_HasCount1()
        {
            var buffer = new CircularBuffer<int>(2);
            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);
            buffer.Clear();
            buffer.Add(42);

            Assert.Equal(1, buffer.Count);
            Assert.Equal(42, buffer[0]);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidCapacity_Throws(int capacity)
        {
            Assert.Throws<ArgumentOutOfRangeException>("capacity", () => new CircularBuffer<int>(capacity));
        }

        [Fact]
        public void ToArray_MutatingReturnedArray_DoesNotAffectBuffer()
        {
            var buffer = new CircularBuffer<int>(3);
            buffer.Add(1);
            buffer.Add(2);
            int[] copy = buffer.ToArray();
            copy[0] = 999;

            Assert.Equal(1, buffer[0]);
        }
    }

    public class ResamplerTests
    {
        [Fact]
        public void Resample_Upsample1To2Hz_InterpolatesLinearly()
        {
            var signal = new SingleChannelSignal(new[] { 0f, 2f, 4f, 8f }, 1f);
            var resampled = Resampler.Resample(signal, 2f);
            Assert.Equal(2f, resampled.Frequency);
            AssertSignal.Equal(new[] { 0f, 1f, 2f, 3f, 4f, 6f, 8f }, resampled.Data, 1e-6f);
        }

        [Fact]
        public void Resample_Downsample2To1Hz_Decimates()
        {
            var signal = new SingleChannelSignal(new[] { 0f, 1f, 2f, 3f, 4f }, 2f);
            var resampled = Resampler.Resample(signal, 1f);
            AssertSignal.Equal(new[] { 0f, 2f, 4f }, resampled.Data, 1e-6f);
        }

        [Fact]
        public void Resample_NonIntegerRatio3To2Hz_Interpolates()
        {
            var signal = new SingleChannelSignal(new[] { 0f, 3f, 6f, 9f }, 3f);
            var resampled = Resampler.Resample(signal, 2f);
            AssertSignal.Equal(new[] { 0f, 4.5f, 9f }, resampled.Data, 1e-6f);
        }

        [Fact]
        public void Resample_LinearSignal100To37Hz_PreservesLine()
        {
            const int n = 100;
            const float f0 = 100f;
            const float f1 = 37f;
            float[] data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / f0;
                data[i] = 2f * t + 1f;
            }

            var resampled = Resampler.Resample(new SingleChannelSignal(data, f0), f1);
            for (int j = 0; j < resampled.Data.Length; j++)
            {
                float t = j / f1;
                Assert.Equal(2f * t + 1f, resampled.Data[j], 1e-4f);
            }
        }
    }

    public class GeneratorTests
    {
        private sealed class FakeParameters : GeneratorParameters { }

        [Fact]
        public void SamplingParameters_100Hz2Sec_Has200Samples()
        {
            var sp = new SamplingParameters(100f, 2f);
            Assert.Equal(200, sp.SampleCount);
        }

        [Fact]
        public void Factory_CreatesExpectedGeneratorsAndValidates()
        {
            Assert.IsType<SineGenerator>(SignalGeneratorFactory.Create(new SineParameters { Period = 1f, Phase = 0f, Amplitude = 1f }));
            Assert.IsType<LineGenerator>(SignalGeneratorFactory.Create(new LineParameters { K = 2f, B = 1f }));
            Assert.IsType<NoiseGenerator>(SignalGeneratorFactory.Create(new NoiseParameters { Range = 1f }));
            Assert.Throws<ArgumentNullException>(() => SignalGeneratorFactory.Create(null));
            Assert.Throws<NotSupportedException>(() => SignalGeneratorFactory.Create(new FakeParameters()));
        }

        [Fact]
        public void SineGenerator_KeyPoints_MatchExpected()
        {
            var gen = new SineGenerator(1f, 0f, 1f);
            var sig = gen.Generate(new SamplingParameters(4f, 1f));
            Assert.Equal(0f, sig.Data[0], 1e-6f);
            Assert.Equal(1f, sig.Data[1], 1e-6f);
            Assert.Equal(0f, sig.Data[2], 1e-6f);
        }

        [Fact]
        public void NoiseGenerator_FixedSeed_IsReproducibleAndInRange()
        {
            var g1 = new NoiseGenerator(2.5f, () => new Random(42));
            var g2 = new NoiseGenerator(2.5f, () => new Random(42));
            var s1 = g1.Generate(new SamplingParameters(100f, 1f));
            var s2 = g2.Generate(new SamplingParameters(100f, 1f));

            AssertSignal.Equal(s1.Data, s2.Data, 1e-6f);
            foreach (float v in s1.Data)
                Assert.InRange(v, -2.5f, 2.5f);
        }
    }

    public class ThresholdAnalyzerTests
    {
        [Fact]
        public void Analyze_WithoutSubscribers_FindsExpectedMarkers()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 1f, 2f, -1f, -2f, 1f }, 10f);
            var analyzer = new ThresholdAnalyzer();

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            Assert.Same(signal, result.Signal);
            Assert.Equal(3, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);
            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
            Assert.Equal(5, result.Markers[2].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[2].Direction);
        }

        [Fact]
        public void Analyze_ThresholdPlateau_ReturnsTwoMarkers()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 0f, 0f, -1f }, 10f);
            var analyzer = new ThresholdAnalyzer();
            var result = analyzer.Analyze(signal, 0f);

            Assert.Equal(2, result.Markers.Count);
            Assert.Equal(1, result.Markers[0].SampleIndex);
            Assert.Equal(CrossingDirection.Up, result.Markers[0].Direction);
            Assert.Equal(3, result.Markers[1].SampleIndex);
            Assert.Equal(CrossingDirection.Down, result.Markers[1].Direction);
        }

        [Fact]
        public void Analyze_UnsubscribeSecondSubscriber_OnlyFirstReceivesSecondRun()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 1f }, 10f);
            var analyzer = new ThresholdAnalyzer();

            int count1 = 0;
            int count2 = 0;
            EventHandler<MarkerDetectedEventArgs> h1 = (s, e) => count1++;
            EventHandler<MarkerDetectedEventArgs> h2 = (s, e) => count2++;

            analyzer.MarkerDetected += h1;
            analyzer.MarkerDetected += h2;
            analyzer.Analyze(signal, 0f);

            Assert.Equal(1, count1);
            Assert.Equal(1, count2);

            analyzer.MarkerDetected -= h2;
            analyzer.Analyze(signal, 0f);

            Assert.Equal(2, count1);
            Assert.Equal(1, count2);
        }

        [Fact]
        public void Subscribers_CountAndJournal_TrackAndResetProperly()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 1f, -1f }, 10f);
            var analyzer = new ThresholdAnalyzer();
            var counter = new CrossingCounterSubscriber();
            var journal = new SignalJournalSubscriber();

            analyzer.MarkerDetected += counter.OnMarkerDetected;
            analyzer.MarkerDetected += journal.OnMarkerDetected;

            analyzer.Analyze(signal, 0f);
            Assert.Equal(1, counter.UpCount);
            Assert.Equal(1, counter.DownCount);
            Assert.Equal(2, journal.Entries.Count);

            counter.Reset();
            journal.Reset();
            Assert.Equal(0, counter.UpCount);
            Assert.Empty(journal.Entries);
        }
    }
}
