using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class GeneratorRequirementTests
    {
        [Theory]
        [InlineData(0f, 1f)]
        [InlineData(-1f, 1f)]
        [InlineData(100f, 0f)]
        [InlineData(100f, -1f)]
        public void SamplingParameters_InvalidValues_Throw(float rate, float duration)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SamplingParameters(rate, duration));
        }

        [Fact]
        public void SamplingParameters_NonIntegerSampleCount_UsesTruncatedCount()
        {
            Assert.Equal(2, new SamplingParameters(2.5f, 1f).SampleCount);
        }

        [Fact]
        public void SineGenerator_InvalidPeriod_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SineGenerator(0f, 0f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SineGenerator(float.NaN, 0f, 1f));
        }

        [Fact]
        public void SineGenerator_NullSampling_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new SineGenerator(1f, 0f, 1f).Generate(null));
        }

        [Fact]
        public void LineGenerator_GeneratesExpectedSamples()
        {
            var signal = new LineGenerator(2f, 3f).Generate(new SamplingParameters(2f, 2f));
            AssertSignal.Equal(new[] { 3f, 4f, 5f, 6f }, signal.Data, 1e-6f);
            Assert.Equal(2f, signal.Frequency);
        }

        [Fact]
        public void LineGenerator_NullSampling_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new LineGenerator(1f, 0f).Generate(null));
        }

        [Fact]
        public void NoiseGenerator_NegativeRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new NoiseGenerator(-0.1f));
        }

        [Fact]
        public void NoiseGenerator_NullSampling_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new NoiseGenerator(1f).Generate(null));
        }

        [Fact]
        public void Factory_CreatesGeneratorFromEachParameterType()
        {
            Assert.IsAssignableFrom<ISignalGenerator>(SignalGeneratorFactory.Create(new SineParameters { Period = 2f }));
            Assert.IsAssignableFrom<ISignalGenerator>(SignalGeneratorFactory.Create(new LineParameters()));
            Assert.IsAssignableFrom<ISignalGenerator>(SignalGeneratorFactory.Create(new NoiseParameters()));
        }
    }

    public class ObserverRequirementTests
    {
        [Fact]
        public void Analyze_NullSignal_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ThresholdAnalyzer().Analyze(null, 0f));
        }

        [Fact]
        public void Analyze_NonFiniteThreshold_Throws()
        {
            var signal = new SingleChannelSignal(new[] { 0f, 1f }, 1f);
            Assert.Throws<ArgumentOutOfRangeException>(() => new ThresholdAnalyzer().Analyze(signal, float.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ThresholdAnalyzer().Analyze(signal, float.PositiveInfinity));
        }

        [Fact]
        public void Analyze_NonFiniteSample_Throws()
        {
            var signal = new SingleChannelSignal(new[] { 0f, float.NaN }, 1f);
            Assert.Throws<ArgumentException>(() => new ThresholdAnalyzer().Analyze(signal, 0f));
        }

        [Fact]
        public void Analyze_EmptySignal_ReturnsNoMarkers()
        {
            var result = new ThresholdAnalyzer().Analyze(new SingleChannelSignal(Array.Empty<float>(), 10f), 0f);
            Assert.Empty(result.Markers);
        }

        [Fact]
        public void SignalMarker_NegativeIndex_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SignalMarker(-1, CrossingDirection.Up));
        }

        [Fact]
        public void SignalMarker_InvalidDirection_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SignalMarker(0, (CrossingDirection)99));
        }

        [Fact]
        public void AnalysisResult_CopiesMarkerCollection()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 1f }, 10f);
            var markers = new List<SignalMarker> { new SignalMarker(1, CrossingDirection.Up) };
            var result = new SignalAnalysisResult(signal, markers);
            markers.Clear();
            Assert.Single(result.Markers);
        }

        [Fact]
        public void AnalysisResult_NullArguments_Throw()
        {
            var signal = new SingleChannelSignal(new[] { 1f }, 1f);
            Assert.Throws<ArgumentNullException>(() => new SignalAnalysisResult(null, new SignalMarker[0]));
            Assert.Throws<ArgumentNullException>(() => new SignalAnalysisResult(signal, null));
        }

        [Fact]
        public void EventArgs_ExposeSignalTimeAndValue()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 2f }, 4f);
            var args = new MarkerDetectedEventArgs(signal, new SignalMarker(1, CrossingDirection.Up));
            Assert.Same(signal, args.Signal);
            Assert.Equal(0.25f, args.Time, 1e-6f);
            Assert.Equal(2f, args.Value);
        }

        [Fact]
        public void EventArgs_NullArguments_Throw()
        {
            var signal = new SingleChannelSignal(new[] { 1f }, 1f);
            var marker = new SignalMarker(0, CrossingDirection.Up);
            Assert.Throws<ArgumentNullException>(() => new MarkerDetectedEventArgs(null, marker));
            Assert.Throws<ArgumentNullException>(() => new MarkerDetectedEventArgs(signal, null));
        }

        [Fact]
        public void Analyzer_WithNoCrossing_DoesNotRaiseEvent()
        {
            int calls = 0;
            var analyzer = new ThresholdAnalyzer();
            analyzer.MarkerDetected += (s, e) => calls++;
            analyzer.Analyze(new SingleChannelSignal(new[] { 1f, 2f, 3f }, 1f), 0f);
            Assert.Equal(0, calls);
        }
    }
}