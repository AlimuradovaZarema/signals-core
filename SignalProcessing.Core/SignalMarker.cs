using System;

namespace SignalProcessing.Core
{
    /// <summary>Неизменяемый маркер пересечения порога.</summary>
    public sealed class SignalMarker
    {
        /// <summary>
        /// Создаёт маркер для указанного индекса отсчёта и направления.
        /// </summary>
        /// <param name="sampleIndex">Индекс отсчёта (>= 0).</param>
        /// <param name="direction">Направление пересечения.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается при отрицательном индексе или недопустимом направлении.</exception>
        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex), "Индекс отсчёта не может быть отрицательным.");
            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction), "Недопустимое направление пересечения.");

            SampleIndex = sampleIndex;
            Direction = direction;
        }

        /// <summary>Индекс отсчёта (>= 0).</summary>
        public int SampleIndex { get; }

        /// <summary>Направление пересечения.</summary>
        public CrossingDirection Direction { get; }
    }
}
