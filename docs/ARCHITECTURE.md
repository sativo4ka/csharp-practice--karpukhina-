# Архитектура: Анализатор текстов и заимствований

## 1. Обзор

Консольное приложение на C# для анализа текстовых документов и поиска потенциальных заимствований между ними. Приложение загружает тексты, нормализует их, строит частотные словари и шинглы (n-граммы), вычисляет метрики сходства пар документов и формирует отчёт с учётом заданного порога. Вся логика анализа изолирована в слое `Core`, а консольный интерфейс и работа с файлами вынесены во внешние слои.

## 2. Структура решения

| Проект | Тип | Ответственность | Зависит от |
|---|---|---|---|
| `TextPlagiarism.Core` | classlib | Модели документов, нормализация, частотный анализ, шинглы, расчёт сходства, интерфейсы | — |
| `TextPlagiarism.App` | console | Парсинг аргументов CLI, загрузка файлов с диска, вывод отчёта и ошибок | `TextPlagiarism.Core` |
| `TextPlagiarism.Tests` | xunit / nunit | Модульные и сценарные тесты по `Test Stories` | `TextPlagiarism.Core` |

**Правило зависимостей:** `Core` ни от чего не зависит и не использует `Console`, UI, файловую систему и сеть. `App` и `Tests` зависят от `Core`, а не друг от друга.

## 3. Компоненты

```mermaid
flowchart LR
    User(["Пользователь CLI"]) --> Cli["Program / CliRunner"]
    subgraph App["TextPlagiarism.App — интерфейс"]
        Cli
        Loader["FileDocumentLoader"]
        ReportWriter["ConsoleReportWriter"]
    end
    subgraph Core["TextPlagiarism.Core — бизнес-логика"]
        Analyzer["PlagiarismAnalyzer"]
        Normalizer["TextNormalizer"]
        Shingler["ShingleGenerator"]
        Similarity["ISimilarityMetric"]
        Models["Document, ComparisonResult, AnalysisOptions"]
        Ports["IDocumentSource, IReportSink"]
    end
    Tests["TextPlagiarism.Tests"] --> Analyzer
    Cli --> Loader
    Cli --> Analyzer
    Cli --> ReportWriter
    Analyzer --> Normalizer
    Analyzer --> Shingler
    Analyzer --> Similarity
    Analyzer --> Models
    Loader -. реализует .-> Ports
    ReportWriter -. реализует .-> Ports
```

## 4. Модель предметной области

```mermaid
classDiagram
    class Document {
        <<record>>
        +string Id
        +string Title
        +string RawText
    }
    class NormalizedDocument {
        <<record>>
        +string DocumentId
        +IReadOnlyList~string~ Tokens
        +IReadOnlyDictionary~string, int~ TermFrequencies
        +IReadOnlySet~string~ Shingles
    }
    class AnalysisOptions {
        <<record>>
        +int ShingleSize
        +double SimilarityThreshold
        +bool RemoveStopWords
    }
    class ComparisonPairResult {
        <<record>>
        +string LeftDocumentId
        +string RightDocumentId
        +double SimilarityScore
        +bool ExceedsThreshold
    }
    class ISimilarityMetric {
        <<interface>>
        +double Calculate(NormalizedDocument left, NormalizedDocument right)
    }
    class JaccardSimilarityMetric {
        +double Calculate(NormalizedDocument left, NormalizedDocument right)
    }
    class PlagiarismAnalyzer {
        -TextNormalizer normalizer
        -ShingleGenerator shingleGenerator
        -ISimilarityMetric similarityMetric
        +Analyze(IEnumerable~Document~ documents, AnalysisOptions options) IReadOnlyList~ComparisonPairResult~
    }
    PlagiarismAnalyzer --> TextNormalizer
    PlagiarismAnalyzer --> ShingleGenerator
    PlagiarismAnalyzer --> ISimilarityMetric
    JaccardSimilarityMetric ..|> ISimilarityMetric
    PlagiarismAnalyzer ..> Document
    PlagiarismAnalyzer ..> NormalizedDocument
    PlagiarismAnalyzer ..> ComparisonPairResult
```

## 5. Ключевой сценарий

```mermaid
sequenceDiagram
    actor U as Пользователь CLI
    participant C as CliRunner
    participant L as FileDocumentLoader
    participant A as PlagiarismAnalyzer
    participant R as ConsoleReportWriter
    U->>C: Запуск с путём к папке, N и порогом
    C->>C: Валидация параметров
    alt некорректные аргументы
        C-->>U: Сообщение об ошибке и код выхода != 0
    else параметры валидны
        C->>L: Загрузить документы
        L-->>C: Список Document
        C->>A: Analyze(documents, options)
        A-->>C: Список ComparisonPairResult
        C->>R: Вывести отчёт
        R-->>U: Таблица/список пар и сходство
    end
```
## 6. Состояния

Для данной предметной области отдельная диаграмма состояний не приводится, поскольку обработка текстовых документов выполняется в виде линейного конвейера преобразований (загрузка, нормализация, вычисление признаков и попарное сравнение) без жизненного цикла сущностей с длительным хранением промежуточных состояний.

## 7. Структуры данных и алгоритмы

| Где | Что выбрано | Почему | Сложность |
|---|---|---|---|
| Частотный словарь слов документа | `Dictionary<string, int>` | Быстрый подсчёт и доступ по токену без повторного сканирования списка | O(1) средний доступ |
| Набор шинглов документа | `HashSet<string>` | Быстрая проверка наличия шингла и вычисление пересечения/объединения для Жаккара | O(1) средняя проверка |
| Формирование шинглов из токенов | Скользящее окно по `IReadOnlyList<string>` | Линейный проход по токенам с окном размера `k` без лишних аллокаций | O(n · k) |
| Попарное сравнение документов | Перебор неупорядоченных пар `(i, j)`, где `i < j` | Каждая пара документов проверяется ровно один раз | O(m²), где m — число документов |

## 8. Паттерны и принципы

| Паттерн | Где | Зачем |
|---|---|---|
| Strategy | `ISimilarityMetric` (`JaccardSimilarityMetric`, при необходимости косинусная мера) | Подменять или добавлять метрики сходства без изменения `PlagiarismAnalyzer` |
| Repository / Port-Adapter | `IDocumentSource`, `IReportSink` и их реализации в `App` | Отделить чтение файлов и вывод в консоль от логики анализа в `Core` |
| Dependency Injection (через конструктор) | `PlagiarismAnalyzer`, `CliRunner` | Передавать зависимости явно и легко подменять их в тестах |

## 9. Ошибки и валидация

| Ситуация | Исключение или результат | Что видит пользователь |
|---|---|---|
| Неверный размер шингла (`<= 0`) или порог вне `[0..1]` | `ArgumentOutOfRangeException` / ошибка валидации опций | Понятное описание допустимого диапазона параметров без стека вызовов |
| Несуществующий путь к файлу или папке | `DirectoryNotFoundException` / `FileNotFoundException` (обрабатывается в `App`) | Сообщение о том, что указанный путь не найден |
| Пустой документ или текст короче шингла | Пустые коллекции токенов/шинглов; сходство `0.0` при отсутствии элементов | Корректный расчёт без падения с `DivideByZeroException` или `ArgumentException` |

## 10. Тестируемость

| Внешняя зависимость | Абстракция | В тестах |
|---|---|---|
| Файловая система | `IDocumentSource` | Передача `Document` напрямую в памяти или `InMemoryDocumentSource` |
| Вывод отчёта | `IReportSink` | Захват строк отчёта в тестовый буфер / `StringBuilder` |
| Метрика сходства | `ISimilarityMetric` | Реальная `JaccardSimilarityMetric` или детерминированный стаб |

**Что и как тестируем:** модульные тесты — нормализация (пунктуация, дефисы, числа, пустые строки), построение частот и шинглов, расчёт метрик; сценарные тесты — `Test Stories` (`TS-01`–`TS-10`) на уровне сервисов и валидации в `tests/TextPlagiarism.Tests/`.

## 11. Решения и компромиссы

| # | Решение | Альтернативы | Почему так |
|---|---|---|---|
| 1 | Попарное сравнение документов в памяти (`O(m²)`) | Внешние поисковые индексы / БД | Для учебного набора текстовых файлов достаточно и не требует внешней инфраструктуры |
| 2 | Разделение на `Core`, `App` и `Tests` | Весь код в одном консольном проекте | Позволяет тестировать `Core` изолированно и соблюдать правило зависимостей |
