using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Операции поэлементного суммирования и склейки сигналов.
    /// </summary>
    public static class SignalOperations
    {
        private const float FrequencyTolerance = 1e-5f;

        /// <summary>
        /// Поэлементно складывает список сигналов одинаковой частоты.
        /// </summary>
        /// <param name="signals">Коллекция сигналов.</param>
        /// <returns>Новый сигнал, являющийся суммой исходных.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если список или любой его элемент равен null.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если список пуст или частоты сигналов различаются.</exception>
        public static SingleChannelSignal Sum(IReadOnlyList<SingleChannelSignal> signals)
        {
            ValidateSignals(signals, out float frequency);

            int maxLength = 0;
            foreach (var s in signals)
            {
                if (s.Data.Length > maxLength)
                    maxLength = s.Data.Length;
            }

            float[] result = new float[maxLength];
            foreach (var s in signals)
            {
                for (int i = 0; i < s.Data.Length; i++)
                {
                    result[i] += s.Data[i];
                }
            }

            return new SingleChannelSignal(result, frequency);
        }

        /// <summary>
        /// Последовательно склеивает сигналы одинаковой частоты.
        /// </summary>
        /// <param name="signals">Коллекция сигналов.</param>
        /// <returns>Новый объединённый сигнал.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если список или любой его элемент равен null.</exception>
        /// <exception cref="ArgumentException">Выбрасывается, если список пуст или частоты сигналов различаются.</exception>
        public static SingleChannelSignal Concat(IReadOnlyList<SingleChannelSignal> signals)
        {
            ValidateSignals(signals, out float frequency);

            int totalLength = 0;
            foreach (var s in signals)
            {
                totalLength += s.Data.Length;
            }

            float[] result = new float[totalLength];
            int offset = 0;
            foreach (var s in signals)
            {
                Array.Copy(s.Data, 0, result, offset, s.Data.Length);
                offset += s.Data.Length;
            }

            return new SingleChannelSignal(result, frequency);
        }

        private static void ValidateSignals(IReadOnlyList<SingleChannelSignal> signals, out float frequency)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals));
            if (signals.Count == 0)
                throw new ArgumentException("Список сигналов не может быть пустым.", nameof(signals));

            for (int i = 0; i < signals.Count; i++)
            {
                if (signals[i] == null)
                    throw new ArgumentNullException(nameof(signals), $"Элемент списка по индексу {i} равен null.");
            }

            frequency = signals[0].Frequency;
            for (int i = 1; i < signals.Count; i++)
            {
                if (Math.Abs(signals[i].Frequency - frequency) > FrequencyTolerance)
                {
                    throw new ArgumentException(
                        $"Частоты сигналов различаются: {frequency} Гц и {signals[i].Frequency} Гц.",
                        nameof(signals));
                }
            }
        }
    }
}
