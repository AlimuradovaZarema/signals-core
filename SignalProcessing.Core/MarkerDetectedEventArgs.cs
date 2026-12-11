using System;

namespace SignalProcessing.Core
{
    /// <summary>Данные события обнаружения маркера.</summary>
    public sealed class MarkerDetectedEventArgs : EventArgs
    {
        /// <summary>
        /// Создаёт аргументы события для сигнала и маркера.
        /// </summary>
        /// <param name="signal">Сигнал.</param>
        /// <param name="marker">Маркер.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если signal или marker равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс маркера не меньше длины данных сигнала.</exception>
        public MarkerDetectedEventArgs(SingleChannelSignal signal, SignalMarker marker)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (marker == null)
                throw new ArgumentNullException(nameof(marker));
            if (marker.SampleIndex >= signal.Data.Length)
                throw new ArgumentOutOfRangeException(nameof(marker), "Индекс маркера выходит за пределы массива данных сигнала.");

            Signal = signal;
            Marker = marker;
            Time = marker.SampleIndex / signal.Frequency;
            Value = signal.Data[marker.SampleIndex];
        }

        /// <summary>Сигнал, в котором обнаружен маркер.</summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>Обнаруженный маркер.</summary>
        public SignalMarker Marker { get; }

        /// <summary>Время отсчёта маркера от начала сигнала, с.</summary>
        public float Time { get; }

        /// <summary>Значение сигнала в отсчёте маркера.</summary>
        public float Value { get; }
    }
}
