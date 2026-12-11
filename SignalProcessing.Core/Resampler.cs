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

            // Число отсчётов определяется длительностью исходного сигнала
            // и новой частотой. Положение точки в исходном массиве считается
            // отдельно через отношение oldFrequency / newFrequency.
            double durationInNewSamples = (double)(n - 1) * newFrequency / oldFrequency;
            int newLength = (int)Math.Floor(durationInNewSamples + 1e-6) + 1;
            float[] dst = new float[newLength];

            double sourceStep = (double)oldFrequency / newFrequency;
            for (int j = 0; j < newLength; j++)
            {
                double position = j * sourceStep;
                int left = (int)Math.Floor(position);

                if (left >= n - 1)
                {
                    dst[j] = src[n - 1];
                }
                else
                {
                    double fraction = position - left;
                    dst[j] = (float)(src[left] + fraction * (src[left + 1] - src[left]));
                }
            }

            return new SingleChannelSignal(dst, newFrequency);
        }
    }
}