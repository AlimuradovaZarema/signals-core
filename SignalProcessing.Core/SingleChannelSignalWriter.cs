using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Запись одноканального сигнала в текстовый файл.
    /// </summary>
    public static class SingleChannelSignalWriter
    {
        /// <summary>
        /// Записывает частоту квантования и отсчёты сигнала в файл.
        /// </summary>
        /// <param name="signal">Сигнал для записи.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если <paramref name="signal"/> или <paramref name="filePath"/> равен null.</exception>
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));

            using (var writer = new StreamWriter(filePath, false))
            {
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));
                foreach (float value in signal.Data)
                {
                    writer.WriteLine(value.ToString("R", CultureInfo.InvariantCulture));
                }
            }
        }
    }
}
