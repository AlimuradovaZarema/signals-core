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
        /// <param name="windowSize">Размер окна (положительное число отсчётов).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="windowSize"/> меньше или равно 0.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize), "Размер окна должен быть положительным.");

            _windowSize = windowSize;
            _window = new CircularBuffer<float>(windowSize);
            Reset();
        }

        /// <summary>
        /// Фильтрует блок отсчётов с сохранением состояния между вызовами.
        /// </summary>
        /// <param name="data">Массив отсчётов.</param>
        /// <returns>Новый массив отфильтрованных значений.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="data"/> равен null.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            float[] output = new float[data.Length];
            if (data.Length == 0)
                return output;

            for (int i = 0; i < data.Length; i++)
            {
                float x = data[i];
                if (!_hasFirstSample)
                {
                    _hasFirstSample = true;
                    for (int k = 0; k < _windowSize - 1; k++)
                    {
                        _window.Add(x);
                    }
                    _sum = (double)(_windowSize - 1) * x;
                }

                float outgoing = _window.IsFull ? _window[0] : data[0];
                _sum = _sum + x - outgoing;
                _window.Add(x);
                output[i] = (float)(_sum / _windowSize);
            }

            return output;
        }

        /// <summary>Сбрасывает состояние фильтра для обработки нового сигнала.</summary>
        public void Reset()
        {
            _window.Clear();
            _sum = 0.0;
            _hasFirstSample = false;
        }
    }
}
