# Архитектура: Анализатор текстов и заимствований

## 1. Обзор

Консольное приложение на C# (.NET 10) для анализа текстовых документов и поиска потенциальных заимствований между ними. Приложение загружает тексты, нормализует их, строит частотные словари и шинглы (n-граммы), вычисляет метрики сходства пар документов и формирует итоговый отчёт с процентом сходства, совпадающими фрагментами и экспортом в Markdown с учётом заданного порога. Вся логика анализа изолирована в слое `Core`, а консольный интерфейс и работа с файлами вынесены во внешние слои.

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
| :--- | :--- | :--- | :--- |
| `TextPlagiarism.Core` | classlib | Модели (`Document`, `PlagiarismReport`), нормализация, частотный анализ, шинглы, расчёт сходства, поиск по папке, генерация отчёта и `MarkdownReportSink` | — |
| `TextPlagiarism.App` | console | Парсинг аргументов CLI, загрузка файлов с диска, вывод отчёта и ошибок | `TextPlagiarism.Core` |
| `TextPlagiarism.Tests` | xunit | Модульные и сценарные тесты по Test Stories, сбор покрытия через `coverlet.collector` | `TextPlagiarism.Core` |

Правило зависимостей: `Core` ни от чего не зависит и не использует `Console`, UI, файловую систему и сеть. `App` и `Tests` зависят от `Core`, а не друг от друга.

## 3. Компоненты

```mermaid
flowchart LR
    User([Пользователь CLI]) --> App

    subgraph App["TextPlagiarism.App — интерфейс"]
        CLI["Program / CliRunner"]
        Loader["FileDocumentLoader"]
        Writer["ConsoleReportWriter"]
    end

    subgraph Core["TextPlagiarism.Core — бизнес-логика"]
        Normalizer["TextNormalizer"]
        Shingles["ShingleGenerator"]
        Similarity["SimilarityCalculator"]
        Searcher["DocumentSimilaritySearcher"]
        ReportGen["PlagiarismReportGenerator"]
        MdSink["MarkdownReportSink"]
    end

    subgraph Tests["TextPlagiarism.Tests"]
        UnitTests["Unit & ScenarioTests (Day 8–9)"]
    end

    CLI --> Loader
    CLI --> ReportGen
    CLI --> MdSink
    CLI --> Writer

    Loader --> Normalizer
    Searcher --> Normalizer
    Searcher --> Shingles
    Searcher --> Similarity
    ReportGen --> Searcher
    ReportGen --> Similarity
    MdSink --> ReportGen

    UnitTests --> Core
```

## 4. Модель предметной области

```mermaid
classDiagram
    class Document {
        +string Id
        +string FilePath
        +string Content
    }

    class SimilarityMetric {
        <<enumeration>>
        Jaccard
        Cosine
    }

    class ComparisonPairResult {
        +string LeftDocumentId
        +string RightDocumentId
        +double Similarity
    }

    class PlagiarismReport {
        +SimilarityMetric Metric
        +double Threshold
        +IReadOnlyList~ComparisonPairResult~ Comparisons
    }

    class TextNormalizer {
        +Normalize(string text) IReadOnlyList~string~
    }

    class ShingleGenerator {
        +BuildShingles(IReadOnlyList~string~ tokens, int size) IReadOnlySet~string~
    }

    class SimilarityCalculator {
        +Calculate(Document left, Document right, SimilarityMetric metric) double
    }

    class DocumentSimilaritySearcher {
        +FindSimilar(IEnumerable~Document~ documents, SimilarityMetric metric, double threshold) IReadOnlyList~ComparisonPairResult~
    }

    class PlagiarismReportGenerator {
        +Generate(IEnumerable~Document~ documents, SimilarityMetric metric, double threshold) PlagiarismReport
    }

    class MarkdownReportSink {
        +WriteReport(string outputPath, PlagiarismReport report) void
    }

    PlagiarismReport "1" *-- "*" ComparisonPairResult
    PlagiarismReport --> SimilarityMetric
    PlagiarismReportGenerator --> DocumentSimilaritySearcher
    PlagiarismReportGenerator --> SimilarityCalculator
    DocumentSimilaritySearcher --> TextNormalizer
    DocumentSimilaritySearcher --> ShingleGenerator
    DocumentSimilaritySearcher --> SimilarityCalculator
    MarkdownReportSink --> PlagiarismReportGenerator
    DocumentSimilaritySearcher ..> Document
```

## 5. Ключевой сценарий

```mermaid
sequenceDiagram
    actor User as Пользователь CLI
    participant CLI as CliRunner
    participant Loader as FileDocumentLoader
    participant ReportGen as PlagiarismReportGenerator
    participant MdSink as MarkdownReportSink
    participant Writer as ConsoleReportWriter

    User->>CLI: Запуск с путём к папке, метрикой, порогом и --out
    CLI->>CLI: Валидация параметров

    alt некорректные аргументы
        CLI-->>User: Сообщение об ошибке и код выхода != 0
    else параметры валидны
        CLI->>Loader: Загрузить документы
        Loader-->>CLI: Список Document
        CLI->>ReportGen: Generate(documents, metric, threshold)
        ReportGen-->>CLI: PlagiarismReport
        opt указан путь отчёта
            CLI->>MdSink: WriteReport(outPath, report)
            MdSink-->>CLI: Файл сохранён (UTF-8)
        end
        CLI->>Writer: Вывести сводку
        Writer-->>User: Итоговый отчёт
    end
```

## 6. Состояния

Для данной предметной области отдельная диаграмма состояний не приводится, поскольку обработка текстовых документов выполняется в виде линейного конвейера преобразований (загрузка, нормализация, вычисление признаков, попарное сравнение и формирование отчёта) без жизненного цикла сущностей с длительным хранением промежуточных состояний.

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
| :--- | :--- | :--- | :--- |
| Частотный словарь слов документа | `Dictionary<string, int>` | Быстрый подсчёт и доступ по токену без повторного сканирования списка | O(1) средний доступ |
| Набор шинглов документа | `HashSet<string>` | Быстрая проверка наличия шингла и вычисление пересечения/объединения для Жаккара | O(1) средняя проверка |
| Формирование шинглов из токенов | Скользящее окно по `IReadOnlyList<string>` | Линейный проход по токенам с окном размера `k` без лишних аллокаций | O(n · k) |
| Попарное сравнение документов | Перебор неупорядоченных пар `(i, j)`, где `i < j` | Каждая пара документов проверяется ровно один раз | O(m²), где `m` — число документов |

## 8. Паттерны и принципы

| Паттерн | Где | Зачем |
| :--- | :--- | :--- |
| Strategy | `SimilarityMetric` / расчёт Жаккара и косинусной меры | Подменять или добавлять метрики сходства без изменения конвейера анализа |
| Repository / Port-Adapter | `MarkdownReportSink` и источники документов | Отделить ввод-вывод файлов и форматирование отчёта от логики анализа в `Core` |
| Dependency Injection (через конструктор) | `PlagiarismReportGenerator`, `MarkdownReportSink`, сервисы `Core` | Передавать зависимости явно и легко подменять их в тестах |

## 9. Ошибки и валидация

| Ситуация | Исключение или результат | Что видит пользователь |
| :--- | :--- | :--- |
| Неверный размер шингла (`<= 0`) или порог вне `[0..1]` | `ArgumentOutOfRangeException` / ошибка валидации опций | Понятное описание допустимого диапазона параметров без стека вызовов |
| Несуществующий путь к файлу, папке или пустой путь отчёта | `DirectoryNotFoundException` / `FileNotFoundException` / `ArgumentException` | Сообщение о том, что путь не найден или задан некорректно |
| Пустой документ или текст короче шингла | Пустые коллекции токенов/шинглов; сходство `0.0` при отсутствии элементов | Корректный расчёт без падения с `DivideByZeroException` или `ArgumentException` |

## 10. Тестируемость

| Внешняя зависимость | Абстракция / подход | В тестах |
| :--- | :--- | :--- |
| Файловая система | Временные директории и `Document` в памяти | Изолированные тесты `ScenarioTests_Day8.cs` и `ScenarioTests_Day9.cs` |
| Вывод отчёта | `MarkdownReportSink` | Проверка сгенерированного Markdown и кодировки UTF-8 |
| Метрика сходства | `SimilarityCalculator` (`Jaccard`, `Cosine`) | Модульные тесты `SimilarityCalculatorTests.cs` и `PlagiarismReportTests.cs` |

Что и как тестируем: модульные тесты (`PlagiarismReportTests.cs`, `SimilarityCalculatorTests.cs`, `DocumentSimilaritySearcherTests.cs`) и сценарные тесты (`ScenarioTests.cs`, `ScenarioTests_Day8.cs`, `ScenarioTests_Day9.cs`) в `tests/TextPlagiarism.Tests/`. Покрытие собирается через `coverlet.collector` (Cobertura); целевой порог по `Core` — ≥ 70 % (фактически 94.6 % строк и 86.1 % веток в CI по итогам PR #19).

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
| :--- | :--- | :--- | :--- |
| 1 | Попарное сравнение документов в памяти (O(m²)) | Внешние поисковые индексы / БД | Для учебного набора текстовых файлов достаточно и не требует внешней инфраструктуры |
| 2 | Разделение на `Core`, `App` и `Tests` | Весь код в одном консольном проекте | Позволяет тестировать `Core` изолированно и соблюдать правило зависимостей |
