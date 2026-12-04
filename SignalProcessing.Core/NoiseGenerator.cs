using System;

namespace SignalProcessing.Core
{
    /// <summary>Генератор равномерно распределённого белого шума.</summary>
    public sealed class NoiseGenerator : ISignalGenerator
    {
        private readonly float _range;
        private readonly Func<Random> _randomFactory;

        /// <summary>
        /// Создаёт генератор шума с размахом в диапазоне [-range, range].
        /// </summary>
        /// <param name="range">Размах шума (>= 0).</param>
        /// <param name="randomFactory">Фабрика генератора случайных чисел.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если размах отрицателен.</exception>
        public NoiseGenerator(float range, Func<Random> randomFactory = null)
        {
            if (range < 0f || float.IsNaN(range) || float.IsInfinity(range))
                throw new ArgumentOutOfRangeException(nameof(range), "Размах шума не может быть отрицательным.");

            _range = range;
            _randomFactory = randomFactory;
        }

        /// <inheritdoc />
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            Random rng = _randomFactory != null ? _randomFactory() : new Random();
            int count = sampling.SampleCount;
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                data[i] = (float)((rng.NextDouble() * 2.0 - 1.0) * _range);
            }
            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
