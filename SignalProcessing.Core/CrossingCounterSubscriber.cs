namespace SignalProcessing.Core
{
    /// <summary>Подписчик: подсчитывает количество пересечений вверх и вниз.</summary>
    public sealed class CrossingCounterSubscriber
    {
        /// <summary>Число пересечений вверх.</summary>
        public int UpCount { get; private set; }

        /// <summary>Число пересечений вниз.</summary>
        public int DownCount { get; private set; }

        /// <summary>Обрабатывает событие обнаружения маркера.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        public void OnMarkerDetected(object sender, MarkerDetectedEventArgs e)
        {
            if (e == null) return;
            if (e.Marker.Direction == CrossingDirection.Up)
                UpCount++;
            else
                DownCount++;
        }

        /// <summary>Сбрасывает счётчики.</summary>
        public void Reset()
        {
            UpCount = 0;
            DownCount = 0;
        }
    }
}
