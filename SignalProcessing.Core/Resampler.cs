using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Передискретизация сигнала линейной интерполяцией.
    /// </summary>
    public static class Resampler
    {
        /// <summary>
        /// Пересчитывает сигнал на новую частоту квантования.
        /// </summary>
        /// <param name="signal">Исходный сигнал.</param>
        /// <param name="newFrequency">Новая частота квантования, Гц.</param>
        /// <returns>Сигнал с новой частотой квантования.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="newFrequency"/> не положительна.</exception>
        public static SingleChannelSignal Resample(SingleChannelSignal signal, float newFrequency)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (newFrequency <= 0f || float.IsNaN(newFrequency) || float.IsInfinity(newFrequency))
                throw new ArgumentOutOfRangeException(nameof(newFrequency), "Новая частота должна быть положительной.");

            float[] src = signal.Data;
            int n = src.Length;
            if (n == 0)
                return new SingleChannelSignal(Array.Empty<float>(), newFrequency);

            float oldFrequency = signal.Frequency;
            double ratio = (double)oldFrequency / newFrequency;
            int newLength = (int)Math.Floor((n - 1) * ratio + 1e-6) + 1;
            float[] dst = new float[newLength];

            for (int j = 0; j < newLength; j++)
            {
                double p = j * ratio;
                int k = (int)Math.Floor(p);
                if (k >= n - 1)
                {
                    dst[j] = src[n - 1];
                }
                else
                {
                    double alpha = p - k;
                    dst[j] = (float)(src[k] + alpha * (src[k + 1] - src[k]));
                }
            }

            return new SingleChannelSignal(dst, newFrequency);
        }
    }
}
