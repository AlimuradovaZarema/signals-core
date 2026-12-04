using System;

namespace SignalProcessing.Core
{
    /// <summary>Генератор синусоидального сигнала.</summary>
    public sealed class SineGenerator : ISignalGenerator
    {
        private readonly float _period;
        private readonly float _phase;
        private readonly float _amplitude;

        /// <summary>
        /// Создаёт генератор синусоиды.
        /// </summary>
        /// <param name="period">Период, с.</param>
        /// <param name="phase">Начальная фаза (сдвиг), с.</param>
        /// <param name="amplitude">Амплитуда сигнала.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если период не положителен.</exception>
        public SineGenerator(float period, float phase, float amplitude)
        {
            if (period <= 0f || float.IsNaN(period) || float.IsInfinity(period))
                throw new ArgumentOutOfRangeException(nameof(period), "Период должен быть строго положительным.");

            _period = period;
            _phase = phase;
            _amplitude = amplitude;
        }

        /// <inheritdoc />
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            int count = sampling.SampleCount;
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = sampling.TimeAt(i);
                data[i] = _amplitude * (float)Math.Sin(2.0 * Math.PI / _period * (t - _phase));
            }
            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
