using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Циклический буфер фиксированной ёмкости.
    /// </summary>
    /// <typeparam name="T">Тип хранимых элементов.</typeparam>
    public sealed class CircularBuffer<T>
    {
        private readonly T[] _buffer;
        private int _start;

        /// <summary>
        /// Создаёт циклический буфер заданной ёмкости.
        /// </summary>
        /// <param name="capacity">Ёмкость буфера (число элементов, больше 0).</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если <paramref name="capacity"/> меньше или равно 0.</exception>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость буфера должна быть положительной.");

            _buffer = new T[capacity];
            _start = 0;
            Count = 0;
        }

        /// <summary>Максимальная ёмкость буфера (число элементов).</summary>
        public int Capacity => _buffer.Length;

        /// <summary>Текущее число элементов в буфере.</summary>
        public int Count { get; private set; }

        /// <summary>Признак полного заполнения буфера.</summary>
        public bool IsFull => Count == Capacity;

        /// <summary>
        /// Добавляет элемент в буфер, при переполнении вытесняя самый старый элемент.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Add(T item)
        {
            if (Count < Capacity)
            {
                int writeIndex = (_start + Count) % Capacity;
                _buffer[writeIndex] = item;
                Count++;
            }
            else
            {
                _buffer[_start] = item;
                _start = (_start + 1) % Capacity;
            }
        }

        /// <summary>
        /// Возвращает элемент по логическому индексу (0 — самый старый, Count - 1 — самый новый).
        /// </summary>
        /// <param name="index">Логический индекс элемента.</param>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается при выходе индекса за пределы [0, Count).</exception>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new ArgumentOutOfRangeException(nameof(index), "Индекс находится вне диапазона элементов буфера.");

                return _buffer[(_start + index) % Capacity];
            }
        }

        /// <summary>Возвращает копию элементов буфера от самого старого к самому новому.</summary>
        public T[] ToArray()
        {
            var copy = new T[Count];
            for (int i = 0; i < Count; i++)
            {
                copy[i] = _buffer[(_start + i) % Capacity];
            }
            return copy;
        }

        /// <summary>Очищает буфер, сохраняя его ёмкость.</summary>
        public void Clear()
        {
            Array.Clear(_buffer, 0, _buffer.Length);
            _start = 0;
            Count = 0;
        }
    }
}
