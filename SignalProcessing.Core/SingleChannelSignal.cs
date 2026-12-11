using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Одноканальный сигнал с фиксированной частотой квантования.
    /// </summary>
    public sealed class SingleChannelSignal
    {
        /// <summary>
        /// Создаёт экземпляр одноканального сигнала.
        /// </summary>
        /// <param name="data">Массив отсчётов сигнала.</param>
        /// <param name="frequency">Частота квантования, Гц.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="data"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="frequency"/> не положительна.</exception>
        public SingleChannelSignal(float[] data, float frequency)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (frequency <= 0f || float.IsNaN(frequency) || float.IsInfinity(frequency))
                throw new ArgumentOutOfRangeException(nameof(frequency), "Частота квантования должна быть положительной.");

            Data = data;
            Frequency = frequency;
        }

        /// <summary>Значения отсчётов сигнала.</summary>
        public float[] Data { get; }

        /// <summary>Частота квантования, Гц.</summary>
        public float Frequency { get; }
    }
}
