using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Офлайн-фильтр скользящего среднего с нечётным размером окна.
    /// </summary>
    public static class OfflineFilter
    {
        /// <summary>
        /// Фильтрует массив отсчётов методом скользящего среднего.
        /// </summary>
        /// <param name="data">Входной массив отсчётов.</param>
        /// <param name="windowSize">Размер окна (положительное нечётное число отсчётов).</param>
        /// <returns>Новый массив отфильтрованных отсчётов.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="data"/> равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="windowSize"/> меньше 1 или чётное.</exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна должен быть положительным и нечётным.");

            int n = data.Length;
            float[] result = new float[n];
            if (n == 0)
                return result;

            int half = (windowSize - 1) / 2;
            for (int i = 0; i < n; i++)
            {
                double sum = 0.0;
                for (int offset = -half; offset <= half; offset++)
                {
                    int idx = i + offset;
                    if (idx < 0)
                        sum += data[0];
                    else if (idx >= n)
                        sum += data[n - 1];
                    else
                        sum += data[idx];
                }
                result[i] = (float)(sum / windowSize);
            }

            return result;
        }
    }
}
