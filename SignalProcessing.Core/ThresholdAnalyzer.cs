using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>Анализатор пересечений порога сигналом.</summary>
    public sealed class ThresholdAnalyzer
    {
        /// <summary>Событие, возникающее при обнаружении каждого пересечения порога.</summary>
        public event EventHandler<MarkerDetectedEventArgs> MarkerDetected;

        /// <summary>
        /// Выполняет поиск пересечений заданного порога в сигнале.
        /// </summary>
        /// <param name="signal">Анализируемый сигнал.</param>
        /// <param name="threshold">Пороговое значение.</param>
        /// <returns>Результат анализа.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если signal равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если threshold равен NaN или бесконечности.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если среди отсчётов сигнала есть NaN или бесконечность.</exception>
        public SignalAnalysisResult Analyze(SingleChannelSignal signal, float threshold)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (float.IsNaN(threshold) || float.IsInfinity(threshold))
                throw new ArgumentOutOfRangeException(nameof(threshold), "Порог не может быть NaN или бесконечностью.");

            float[] data = signal.Data;
            for (int i = 0; i < data.Length; i++)
            {
                if (float.IsNaN(data[i]) || float.IsInfinity(data[i]))
                    throw new ArgumentException("Сигнал содержит NaN или бесконечность.", nameof(signal));
            }

            var markers = new List<SignalMarker>();
            for (int i = 1; i < data.Length; i++)
            {
                float prev = data[i - 1];
                float curr = data[i];

                if (prev < threshold && curr >= threshold)
                {
                    var marker = new SignalMarker(i, CrossingDirection.Up);
                    markers.Add(marker);
                    MarkerDetected?.Invoke(this, new MarkerDetectedEventArgs(signal, marker));
                }
                else if (prev >= threshold && curr < threshold)
                {
                    var marker = new SignalMarker(i, CrossingDirection.Down);
                    markers.Add(marker);
                    MarkerDetected?.Invoke(this, new MarkerDetectedEventArgs(signal, marker));
                }
            }

            return new SignalAnalysisResult(signal, markers);
        }
    }
}
