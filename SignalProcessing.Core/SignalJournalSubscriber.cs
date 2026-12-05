using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>Подписчик: накапливает строки журнала маркеров.</summary>
    public sealed class SignalJournalSubscriber
    {
        private readonly List<string> _entries = new List<string>();

        /// <summary>Накопленные строки журнала.</summary>
        public IReadOnlyList<string> Entries => _entries.AsReadOnly();

        /// <summary>Обрабатывает событие обнаружения маркера.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        public void OnMarkerDetected(object sender, MarkerDetectedEventArgs e)
        {
            if (e == null) return;
            string dirText = e.Marker.Direction == CrossingDirection.Up ? "вверх" : "вниз";
            _entries.Add($"{e.Time:F3}; {e.Value}; {dirText}");
        }

        /// <summary>Очищает журнал.</summary>
        public void Reset()
        {
            _entries.Clear();
        }
    }
}
