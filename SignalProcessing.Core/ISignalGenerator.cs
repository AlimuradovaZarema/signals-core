namespace SignalProcessing.Core
{
    /// <summary>Стратегия генерации сигнала.</summary>
    public interface ISignalGenerator
    {
        /// <summary>Генерирует сигнал по параметрам дискретизации.</summary>
        /// <param name="sampling">Параметры дискретизации.</param>
        SingleChannelSignal Generate(SamplingParameters sampling);
    }
}
