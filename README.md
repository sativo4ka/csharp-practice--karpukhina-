# TextPlagiarism - анализатор текстов и заимствований

Учебная практика по C# · Тема № 14 · Карпухина Александра, группа 3П3 · `@sativo4ka`

## О продукте

**TextPlagiarism** анализирует схожесть текстов и формирует отчёты о заимствованиях. Реализованы пользовательские истории **US-01–US-07**: загрузка документов из папки, нормализация текста и стоп-слова, частотный словарь, n-граммы и шинглы, коэффициент Жаккара и косинусное сходство, поиск похожих документов и итоговый отчёт с совпадающими фрагментами. До начала проверки ядро опирается на контракты из `Abstractions`, а отчётность оформляется через `PlagiarismReportGenerator` и `MarkdownReportSink`.

## Запуск

Нужен **.NET 10 SDK**. Откройте терминал в корне репозитория и выполните команды по очереди:

```bash
dotnet restore
dotnet build --no-restore
dotnet test --no-build
dotnet run --project src/TextPlagiarism.App/TextPlagiarism.App.csproj
```

| Компонент | Назначение |
| :--- | :--- |
| `src/TextPlagiarism.App` | Точка входа консольного решения, подключающая `TextPlagiarism.Core`. |
| `src/TextPlagiarism.Core` | Библиотека с `Abstractions`, `Models` (`PlagiarismReport`), `Services` (`PlagiarismReportGenerator`), `Reporting` (`MarkdownReportSink`) и `Storage`. |
| `tests/TextPlagiarism.Tests` | Модульные и сценарные тесты xUnit (`Unit/`, `Scenarios/`, `PlagiarismReportTests.cs`, `SimilarityCalculatorTests.cs`, `DocumentSimilaritySearcherTests.cs`, `SkeletonSmokeTests.cs`). |

В репозитории:
- `docs/ARCHITECTURE.md` содержит описание слоёв и диаграммы;
- `docs/STORIES.md` связывает пользовательские истории `US-01–US-07` и тестовые сценарии;
- `docs/PLAN.md` фиксирует контрольные точки, бэклог PR и риски.

## Примеры работы

### Проверка сборки и запуска

```bash
dotnet build -c Release
dotnet run -c Release --no-build --project src/TextPlagiarism.App/TextPlagiarism.App.csproj
```

### Проверка бэклога и слияний в `main`

1. Подтяните актуальный `main` (`git checkout main && git pull origin main`).
2. Проверьте, что влиты PR `#7` (`US-01`), `#8` (`US-02`), `#10` (`US-03`), `#11` (`US-04`), `#13` (`US-05`), `#14` (`US-06`) и `#17` (`US-07`).
3. Запустите `dotnet test` и убедитесь, что все тесты зелёные.
4. Откройте отчёт по `TextPlagiarism.Core` и сверьте метрики с целью покрытия (≥ 70 %).

### Состав тестов

```text
TextPlagiarism.Tests (net10.0)
- DocumentSimilaritySearcherTests.cs
- PlagiarismReportTests.cs
- SimilarityCalculatorTests.cs
- SkeletonSmokeTests.cs
- Scenarios/ (включая ScenarioTests_Day8.cs и ScenarioTests_Day9.cs)
```

## Тесты

В проекте выполняется набор модульных и сценарных тестов xUnit (`net10.0`). Результат локального прогона — **27/27** успешных проверок(0 ошибок, 0 пропущено). Покрытие `TextPlagiarism.Core` — **94.6 %** по строкам и **86.1 %** по веткам(цель по плану — ≥ 70 %).

После сборки первая команда прогоняет весь набор тестов, вторая запускает сборку в режиме `Release` без восстановления пакетов, третья проверяет запуск `TextPlagiarism.App`:

```bash
dotnet test --no-build
dotnet build -c Release --no-build
dotnet run --project src/TextPlagiarism.App/TextPlagiarism.App.csproj
```

Отчёт о проверках и последние прогоны доступны во вкладке **Actions** в репозитории `https://github.com/sativo4ka/csharp-practice--karpukhina-`.

## Архитектура

- **`TextPlagiarism.Core`** содержит модели предметной области, контракты, расчёт частот, n-грамм/шинглов и метрик сходства, поиск документов, генератор `PlagiarismReport` и вывод в `MarkdownReportSink`.
- **`TextPlagiarism.App`** подключает `TextPlagiarism.Core` и предоставляет точку входа (`Program.cs`).
- **`TextPlagiarism.Tests`** проверяет логику ядра и сценарии работы.

В описании архитектуры есть схемы компонентов, классов и потоков данных (`docs/ARCHITECTURE.md`).

## Истории

Реализованы семь пользовательских историй (`US-01–US-07`), влитых в `main` через PR `#7`, `#8`, `#10`, `#11`, `#13`, `#14` и `#17`. Связь историй, тестовых сценариев и сроков зафиксирована в `docs/STORIES.md` и `docs/PLAN.md`.

## Команда и роли

| Участник | Зона ответственности |
| :--- | :--- |
| Карпухина Александра, 3П3 · `@sativo4ka` | Соло. Проектирование, ядро `Core`, приложение `App`, тесты и документация. |

## Как мы использовали ИИ

ИИ использовался как вспомогательное средство при анализе требований, декомпозиции задач и планировании этапов практики. Реализация и корректность изменений проверялись сборкой решения, прогоном тестов xUnit и контролем статуса проверок в репозитории.

## Исходное задание и шаблон проекта

Бронь темы № 14 (`ithub-csharp-2026-autumn/practice-hub#8`), соавтор коммитов: `Co-authored-by: Andrei Shpatovich <shpatovichad@ithub.ru>`, ревьюер `sa-teach`.
