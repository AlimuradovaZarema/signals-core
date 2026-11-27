# signals-core

Библиотека предметной логики `SignalProcessing.Core` (.NET Framework 4.8) и проект модульных тестов `SignalProcessing.Core.Tests` (xUnit 2.x).

## Связанные репозитории

Библиотека используется приложением из репозитория:
https://github.com/AlimuradovaZarema/signals-generator-app

Оба репозитория клонируются в один родительский каталог рядом друг с другом:
```
D:\<рабочий каталог>\
├── signals-core\
└── signals-generator-app\
```
Библиотека собирается самостоятельно и не зависит от пользовательского интерфейса.

## Состав библиотеки

| Класс | Назначение | Выбрасываемые исключения |
|---|---|---|
| `SingleChannelSignal` | Хранит массив отсчётов и частоту квантования (Гц) | `ArgumentNullException` (data == null), `ArgumentOutOfRangeException` (frequency <= 0) |
| `SingleChannelSignalWriter` | Записывает сигнал в текстовый файл (InvariantCulture) | `ArgumentNullException` (signal или filePath == null) |
| `SingleChannelSignalReader` | Читает сигнал из текстового файла | `ArgumentNullException`, `InvalidDataException` (ошибка формата или строки) |
| `OfflineFilter` | Офлайн-фильтр скользящего среднего | `ArgumentNullException` (data == null), `ArgumentOutOfRangeException` (windowSize <= 0 или чётное) |
| `OnlineFilter` | Потоковый фильтр скользящего среднего на базе циклического буфера | `ArgumentOutOfRangeException` (windowSize <= 0), `ArgumentNullException` (data == null) |
| `CircularBuffer<T>` | Циклический буфер фиксированной ёмкости | `ArgumentOutOfRangeException` (capacity <= 0 или индекс вне диапазона) |
| `SignalOperations` | Поэлементное суммирование (`Sum`) и склейка (`Concat`) сигналов | `ArgumentNullException`, `ArgumentException` (пустой список или расхождение частот) |
| `Resampler` | Передискретизация сигнала линейной интерполяцией | `ArgumentNullException` (signal == null), `ArgumentOutOfRangeException` (newFrequency <= 0) |
| `SamplingParameters` | Неизменяемые параметры дискретизации (частота, длительность) | `ArgumentOutOfRangeException` (samplingRate <= 0 или duration <= 0) |
| `ISignalGenerator`, `SineGenerator`, `LineGenerator`, `NoiseGenerator` | Стратегии генерации сигналов | `ArgumentOutOfRangeException` (period <= 0 или range < 0), `ArgumentNullException` |
| `SignalGeneratorFactory` | Простая фабрика создания генераторов по параметрам | `ArgumentNullException`, `NotSupportedException` |
| `SignalMarker`, `SignalAnalysisResult`, `MarkerDetectedEventArgs`, `ThresholdAnalyzer` | Поиск пересечений порога и уведомление подписчиков через событие `MarkerDetected` | `ArgumentNullException`, `ArgumentOutOfRangeException`, `ArgumentException` (NaN/Infinity в сигнале) |
| `CrossingCounterSubscriber`, `SignalJournalSubscriber` | Подписчики на событие `MarkerDetected` (подсчёт и журнал) | — |

## Запуск тестов

Требуются NuGet-пакеты: `xunit` (2.x), `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`.
Запуск выполняется в Visual Studio: меню **Test → Test Explorer → Run All Tests**.
