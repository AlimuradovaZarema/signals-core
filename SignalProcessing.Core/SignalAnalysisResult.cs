using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>Результат анализа сигнала на пересечение порога.</summary>
    public sealed class SignalAnalysisResult
    {
        private readonly List<SignalMarker> _markers;

        /// <summary>
        /// Создаёт неизменяемый результат анализа.
        /// </summary>
        /// <param name="signal">Анализируемый сигнал.</param>
        /// <param name="markers">Коллекция маркеров.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если signal, markers или любой маркер равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс маркера выходит за пределы массива данных сигнала.</exception>
        public SignalAnalysisResult(SingleChannelSignal signal, IEnumerable<SignalMarker> markers)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (markers == null)
                throw new ArgumentNullException(nameof(markers));

            _markers = new List<SignalMarker>();
            foreach (var marker in markers)
            {
                if (marker == null)
                    throw new ArgumentNullException(nameof(markers), "Коллекция маркеров содержит null.");
                if (marker.SampleIndex >= signal.Data.Length)
                    throw new ArgumentOutOfRangeException(nameof(markers), "Индекс маркера выходит за пределы массива данных сигнала.");

                _markers.Add(marker);
            }

            Signal = signal;
            Markers = _markers.AsReadOnly();
        }

        /// <summary>Анализируемый сигнал.</summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>Найденные маркеры.</summary>
        public IReadOnlyList<SignalMarker> Markers { get; }
    }
}
