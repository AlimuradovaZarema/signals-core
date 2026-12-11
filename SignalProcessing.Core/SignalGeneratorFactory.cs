using System;

namespace SignalProcessing.Core
{
    /// <summary>Простая фабрика генераторов сигналов.</summary>
    public static class SignalGeneratorFactory
    {
        /// <summary>
        /// Создаёт генератор по объекту параметров.
        /// </summary>
        /// <param name="parameters">Параметры генератора.</param>
        /// <returns>Экземпляр генератора.</returns>
        /// <exception cref="ArgumentNullException">Выбрасывается, если parameters равен null.</exception>
        /// <exception cref="NotSupportedException">Выбрасывается при неподдерживаемом типе параметров.</exception>
        public static ISignalGenerator Create(GeneratorParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            switch (parameters)
            {
                case SineParameters sine:
                    return new SineGenerator(sine.Period, sine.Phase, sine.Amplitude);
                case LineParameters line:
                    return new LineGenerator(line.K, line.B);
                case NoiseParameters noise:
                    return new NoiseGenerator(noise.Range);
                default:
                    throw new NotSupportedException($"Неподдерживаемый тип: {parameters.GetType().Name}");
            }
        }
    }
}
