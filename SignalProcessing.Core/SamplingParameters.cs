using System;

namespace SignalProcessing.Core
{
    /// <summary>Параметры дискретизации сигнала.</summary>
    public sealed class SamplingParameters
    {
        /// <summary>
        /// Создаёт неизменяемый набор параметров дискретизации.
        /// </summary>
        /// <param name="samplingRate">Частота квантования, Гц.</param>
        /// <param name="duration">Длительность сигнала, с.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается при неположительных значениях.</exception>
        public SamplingParameters(float samplingRate, float duration)
        {
            if (samplingRate <= 0f || float.IsNaN(samplingRate) || float.IsInfinity(samplingRate))
                throw new ArgumentOutOfRangeException(nameof(samplingRate), "Частота квантования должна быть положительной.");
            if (duration <= 0f || float.IsNaN(duration) || float.IsInfinity(duration))
                throw new ArgumentOutOfRangeException(nameof(duration), "Длительность должна быть положительной.");

            SamplingRate = samplingRate;
            Duration = duration;
        }

        /// <summary>Частота квантования, Гц.</summary>
        public float SamplingRate { get; }

        /// <summary>Длительность сигнала, с.</summary>
        public float Duration { get; }

        /// <summary>Число отсчётов сигнала.</summary>
        public int SampleCount => (int)(SamplingRate * Duration);

        /// <summary>Возвращает момент времени отсчёта с заданным индексом, с.</summary>
        /// <param name="index">Индекс отсчёта.</param>
        public float TimeAt(int index) => index / SamplingRate;
    }
}
