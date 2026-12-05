# Сборка и тесты

## Требования

| Инструмент | Версия | Примечание |
|---|---|---|
| .NET SDK | 11.0.100 | Зафиксирован в [global.json](../global.json), `rollForward: latestFeature` |
| Целевой рантайм | .NET 10 | `TargetFramework = net10.0` (LTS) |
| ОС | Windows 10/11 x64, Linux x64 | macOS не целевая на M0–M3 |
| Git | 2.x | |

## Команды

```powershell
# Сборка всего решения
dotnet build Tessaria.slnx -c Debug

# Тесты (Microsoft.Testing.Platform)
dotnet test

# Запуск заглушек
dotnet run --project server\Tessaria.Server
dotnet run --project client\Tessaria.Client
dotnet run --project launcher\Tessaria.Launcher

# Форматирование
dotnet format Tessaria.slnx
```

Обёртки:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build.ps1 -Configuration Release
powershell -ExecutionPolicy Bypass -File .\scripts\test.ps1
```

## Устройство сборки

- `Directory.Build.props` задаёт общие свойства: `net10.0`, nullable, предупреждения как
  ошибки, детерминированную сборку, версию `0.1.0`.
- `Directory.Packages.props` — центральное управление версиями пакетов. В проектах
  указывается только `PackageReference` без `Version`.
- Решение `Tessaria.slnx` — формат .slnx (поддерживается .NET SDK 10+ и актуальными IDE).

## Тесты

Проект `tests/Tessaria.Sdk.Contracts.Tests` использует xunit.v3 как приложение
Microsoft.Testing.Platform. Режим `dotnet test` включается секцией в `global.json`:

```json
"test": { "runner": "Microsoft.Testing.Platform" }
```

Если `dotnet test` сообщает *«Testing with VSTest target is no longer supported»*,
значит секция `test` отсутствует или SDK старше 10: VSTest-режим для MTP на .NET 10+
отключён.

Запуск конкретного теста:

```powershell
dotnet test -- --filter-method "*ContentIdTests*"
```

## CI

`.github/workflows/ci.yml` собирает, тестирует и проверяет форматирование решения на
`windows-latest` и `ubuntu-latest` в конфигурации `Release`. Версия SDK берётся из
`global.json`.

Локальная проверка перед PR:

```powershell
dotnet build Tessaria.slnx -c Release
dotnet test -c Release
dotnet format Tessaria.slnx --verify-no-changes
```

## Зависимости и обновления

- Версии NuGet-пакетов живут **только** в `Directory.Packages.props` (центральное
  управление). В проектах указывается `PackageReference` без `Version`.
- `dependabot.yml` открывает PR на обновления NuGet и GitHub Actions: weekly,
  до 5 открытых PR, minor/patch объединяются в один PR-группу.
- Обновлённые версии Actions проверяются самим dependabot-веткой: PR мержится,
  только если его CI зелёный.
- Ручное обновление пакета:
  1. Проверить доступные версии: `dotnet list package --outdated`.
  2. Обновить версию в `Directory.Packages.props`.
  3. `dotnet restore && dotnet build Tessaria.slnx -c Release && dotnet test -c Release`.
  4. Оформить ветку `chore(deps)/...` и PR; зафиксировать в описании, что проверено.
- Major-обновления пакетов не применяются автоматически: их оценивают отдельно
  (breaking changes, новое API) и при необходимости заводят задачу с меткой
  `area:build`.

## Visual Studio Code

Рекомендуемые расширения заданы в `.vscode/extensions.json`: C# Dev Kit,
.NET Runtime и EditorConfig — VS Code предложит их при первом открытии папки.

Готовые задачи (Terminal → Run Task... или `Ctrl+Shift+B` для сборки по умолчанию):

| Задача | Действие |
|---|---|
| `build (Debug)` / `build (Release)` | сборка решения |
| `test` | запуск всех тестов |
| `format: verify` | проверка форматирования |
| `validate content` | проверка контента TOML |
| `run: server` | запуск сервера в фоне |
| `run: client (smoke)` | запуск клиента с авто-закрытием |

Конфигурации запуска (Run and Debug): `Client`, `Client (smoke)`, `Server`,
`SDK CLI: validate content` — с предварительной сборкой Debug.

## Диагностика

| Симптом | Причина и решение |
|---|---|
| `error NU1008: версия пакета задана в проекте` | Версия указана в `PackageReference`; перенесите её в `Directory.Packages.props` |
| `error NU1507` | Несколько источников NuGet; оставьте только `nuget.org` |
| `Не удалось найти решение или каталог "Tessaria.sln"` | Решение имеет расширение `.slnx` |
| Тесты не находятся | Проект должен иметь `OutputType=Exe` и ссылку на `xunit.v3` |
| Кириллица в консоли «кракозябрами» | Запускайте `chcp 65001` или PowerShell 7 |
