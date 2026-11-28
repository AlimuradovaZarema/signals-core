using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Чтение одноканального сигнала из текстового файла.
    /// </summary>
    public static class SingleChannelSignalReader
    {
        /// <summary>
        /// Считывает сигнал из файла. Первая строка — частота в Гц, последующие — отсчёты.
        /// </summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <returns>Прочитанный сигнал.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если путь к файлу не задан.</exception>
        /// <exception cref="InvalidDataException">Выбрасывается при некорректном формате или значении в файле.</exception>
        public static SingleChannelSignal Read(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
                throw new InvalidDataException("Ошибка в строке 1: файл пуст.");

            if (!float.TryParse(lines[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float frequency)
                || float.IsNaN(frequency) || float.IsInfinity(frequency) || frequency <= 0f)
            {
                throw new InvalidDataException($"Ошибка в строке 1: некорректная частота квантования '{lines[0]}'.");
            }

            var values = new float[lines.Length - 1];
            for (int i = 1; i < lines.Length; i++)
            {
                if (!float.TryParse(lines[i], NumberStyles.Float, CultureInfo.InvariantCulture, out float sample)
                    || float.IsNaN(sample) || float.IsInfinity(sample))
                {
                    throw new InvalidDataException($"Ошибка в строке {i + 1}: некорректное значение отсчёта '{lines[i]}'.");
                }
                values[i - 1] = sample;
            }

            return new SingleChannelSignal(values, frequency);
        }
    }
}
