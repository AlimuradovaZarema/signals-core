namespace SignalProcessing.Core
{
    /// <summary>Базовый класс параметров генератора.</summary>
    public abstract class GeneratorParameters { }

    /// <summary>Параметры синусоидального сигнала.</summary>
    public sealed class SineParameters : GeneratorParameters
    {
        /// <summary>Период, с.</summary>
        public float Period { get; set; }
        /// <summary>Фаза (сдвиг), с.</summary>
        public float Phase { get; set; }
        /// <summary>Амплитуда (масштабирующий коэффициент).</summary>
        public float Amplitude { get; set; }
    }

    /// <summary>Параметры линейного сигнала y = k*t + b.</summary>
    public sealed class LineParameters : GeneratorParameters
    {
        /// <summary>Наклон прямой.</summary>
        public float K { get; set; }
        /// <summary>Свободный член.</summary>
        public float B { get; set; }
    }

    /// <summary>Параметры белого шума на отрезке [-Range, Range].</summary>
    public sealed class NoiseParameters : GeneratorParameters
    {
        /// <summary>Размах шума.</summary>
        public float Range { get; set; }
    }
}
