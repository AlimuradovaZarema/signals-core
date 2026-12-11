using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Онлайн-фильтр скользящего среднего на базе циклического буфера.
    /// </summary>
    public sealed class OnlineFilter
    {
        private readonly int _windowSize;
        private readonly CircularBuffer<float> _window;
        private double _sum;
        private bool _hasFirstSample;

        /// <summary>
        /// Создаёт онлайн-фильтр с заданным размером окна.
        /// </summary>
        /// <param name="windowSize">Размер окна в отсчётах (положительное целое число).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если размер окна не положителен.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна должен быть положительным.");

            _windowSize = windowSize;
            _window = new CircularBuffer<float>(windowSize);
            Reset();
        }

        /// <summary>
        /// Фильтрует блок отсчётов, сохраняя состояние между вызовами.
        /// Отсчёты до начала сигнала дополняются первым значением сигнала.
        /// </summary>
        /// <param name="data">Массив входных отсчётов.</param>
        /// <returns>Новый массив отфильтрованных отсчётов той же длины.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если массив data равен null.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            float[] output = new float[data.Length];
            if (data.Length == 0)
                return output;

            for (int i = 0; i < data.Length; i++)
            {
                float sample = data[i];

                if (!_hasFirstSample)
                {
                    // Предыстория состоит из windowSize - 1 копий первого отсчёта.
                    for (int k = 0; k < _windowSize - 1; k++)
                        _window.Add(sample);

                    _sum = (double)(_windowSize - 1) * sample;
                    _hasFirstSample = true;
                }

                // Пока окно ещё не заполнено (это первый отсчёт), вычитать нечего.
                float outgoing = _window.IsFull ? _window[0] : 0f;
                _sum += sample - outgoing;
                _window.Add(sample);
                output[i] = (float)(_sum / _windowSize);
            }

            return output;
        }

        /// <summary>Сбрасывает состояние; следующий вызов Filter начинает новый сигнал.</summary>
        public void Reset()
        {
            _window.Clear();
            _sum = 0.0;
            _hasFirstSample = false;
        }
    }
}