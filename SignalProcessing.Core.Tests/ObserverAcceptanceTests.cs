using System;
using System.Collections.Generic;
using SignalProcessing.Core;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class ObserverAcceptanceTests
    {
        [Fact]
        public void SignalMarker_ValidValues_AreStored()
        {
            var marker = new SignalMarker(3, CrossingDirection.Up);

            Assert.Equal(3, marker.SampleIndex);
            Assert.Equal(CrossingDirection.Up, marker.Direction);
        }

        [Fact]
        public void AnalysisResult_InvalidIndexAndNullMarker_ThrowExpectedExceptions()
        {
            var signal = new SingleChannelSignal(new[] { 1f }, 10f);
            Assert.Throws<ArgumentOutOfRangeException>(
                "markers",
                () => new SignalAnalysisResult(signal,
                    new[] { new SignalMarker(1, CrossingDirection.Up) }));

            Assert.Throws<ArgumentNullException>(
                "markers",
                () => new SignalAnalysisResult(signal, new SignalMarker[] { null }));
        }

        [Fact]
        public void AnalysisResult_MarkersView_IsNotMutableList()
        {
            var signal = new SingleChannelSignal(new[] { 0f, 1f }, 10f);
            var markers = new List<SignalMarker>
            {
                new SignalMarker(1, CrossingDirection.Up)
            };

            SignalAnalysisResult result = new SignalAnalysisResult(signal, markers);

            Assert.False(result.Markers is List<SignalMarker>);
            markers.Add(new SignalMarker(0, CrossingDirection.Down));
            Assert.Single(result.Markers);
        }

        [Fact]
        public void EventArgs_InvalidMarkerIndex_Throws()
        {
            var signal = new SingleChannelSignal(new[] { 1f }, 10f);
            var marker = new SignalMarker(1, CrossingDirection.Down);

            Assert.Throws<ArgumentOutOfRangeException>(
                "marker", () => new MarkerDetectedEventArgs(signal, marker));
        }

        [Fact]
        public void Analyze_EventContainsSameMarkerAndSignal_AndDoesNotMutateSignal()
        {
            float[] values = { -1f, 1f, -1f };
            float[] before = (float[])values.Clone();
            var signal = new SingleChannelSignal(values, 10f);
            var analyzer = new ThresholdAnalyzer();
            object eventSender = null;
            MarkerDetectedEventArgs eventArgs = null;
            analyzer.MarkerDetected += (sender, args) =>
            {
                eventSender = sender;
                eventArgs = args;
            };

            SignalAnalysisResult result = analyzer.Analyze(signal, 0f);

            Assert.Same(analyzer, eventSender);
            Assert.Same(signal, eventArgs.Signal);
            Assert.Same(result.Markers[0], eventArgs.Marker);
            Assert.Equal(0.1f, eventArgs.Time, 1e-6f);
            AssertSignal.Equal(before, signal.Data);
        }

        [Fact]
        public void Analyze_NegativeInfinityThreshold_ThrowsBeforeRaisingEvents()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 1f }, 10f);
            var analyzer = new ThresholdAnalyzer();
            int eventCount = 0;
            analyzer.MarkerDetected += (sender, args) => eventCount++;

            Assert.Throws<ArgumentOutOfRangeException>(
                "threshold",
                () => analyzer.Analyze(signal, float.NegativeInfinity));
            Assert.Equal(0, eventCount);
        }

        [Fact]
        public void Analyze_InvalidSampleAfterPotentialCrossing_ThrowsBeforeRaisingEvents()
        {
            var signal = new SingleChannelSignal(new[] { -1f, 1f, float.NaN }, 10f);
            var analyzer = new ThresholdAnalyzer();
            int eventCount = 0;
            analyzer.MarkerDetected += (sender, args) => eventCount++;

            Assert.Throws<ArgumentException>(
                "signal", () => analyzer.Analyze(signal, 0f));
            Assert.Equal(0, eventCount);
        }

        [Fact]
        public void Analyze_OneSampleAndNoCrossings_ReturnsEmptyMarkers()
        {
            var analyzer = new ThresholdAnalyzer();
            Assert.Empty(analyzer.Analyze(
                new SingleChannelSignal(new[] { 1f }, 10f), 0f).Markers);
            Assert.Empty(analyzer.Analyze(
                new SingleChannelSignal(new[] { 1f, 2f, 3f }, 10f), 0f).Markers);
        }
    }
}