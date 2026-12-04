using System;

namespace SignalProcessing.Core
{
    /// <summary>Генератор линейного сигнала.</summary>
    public sealed class LineGenerator : ISignalGenerator
    {
        private readonly float _k;
        private readonly float _b;

        /// <summary>Создаёт генератор прямой y = k*t + b.</summary>
        /// <param name="k">Угловой коэффициент.</param>
        /// <param name="b">Свободный член.</param>
        public LineGenerator(float k, float b)
        {
            _k = k;
            _b = b;
        }

        /// <inheritdoc />
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            int count = sampling.SampleCount;
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = sampling.TimeAt(i);
                data[i] = _k * t + _b;
            }
            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
