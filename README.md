# Tessaria

Открытая воксельная MMO-песочница с мирами-островами: классы, снаряжение, данжи,
коллекции и совместная игра на собственном выделенном сервере.

Проект пишется с нуля: собственный движок, собственный контент и собственные ассеты.
Мы вдохновлялись жанром воксельных MMO, но не используем и не распространяем код,
ассеты, тексты и торговые марки каких-либо коммерческих игр. Подробности — в
[docs/licensing.md](docs/licensing.md).

## Статус

**M0 — инфраструктура.** Собирается, тестируется и документируется каркас репозитория;
игровой функциональности ещё нет. План вех — [docs/roadmap.md](docs/roadmap.md).

## Состав репозитория

| Путь | Назначение |
|---|---|
| [engine/](engine/) | Движок: единый API над окном, вводом, графикой, звуком, ECS и сериализацией |
| [sdk/](sdk/) | Контракты контента и протокола, Studio (редактор), CLI (проверка контента) |
| [server/](server/) | `DedicatedServer`: авторитетная симуляция без клиентской части |
| [client/](client/) | Клиент: рендер, ввод, встроенный сервер для одиночной игры |
| [launcher/](launcher/) | Лаунчер: обновления, проверка целостности, запуск клиента |
| [content/](content/) | Контент в TOML: блоки, биомы, миры, классы, мобы, лут |
| [tests/](tests/) | Модульные тесты (xunit.v3, Microsoft.Testing.Platform) |
| [docs/](docs/) | Архитектура, вехи, конвенции, ADR, юридическая рамка |
| [.github/](.github/) | CI, шаблоны, план Issues и Milestones |

## Быстрый старт

Требования: Windows 10/11 x64 или Linux x64, .NET SDK **11.0.100** (зафиксирован в
[global.json](global.json)), Git. Целевой рантайм — **.NET 10 (LTS)**.

```powershell
dotnet build Tessaria.slnx -c Debug
dotnet test
dotnet run --project server\Tessaria.Server
dotnet run --project sdk\Tessaria.Sdk.Cli -- validate content
```

Скрипты-обёртки:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\test.ps1
```

Подробнее — [docs/build.md](docs/build.md).

## Документация

- [docs/vision.md](docs/vision.md) — цели, принципы и границы проекта.
- [docs/architecture.md](docs/architecture.md) — компоненты, слои, сценарии запуска.
- [docs/roadmap.md](docs/roadmap.md) — вехи M0–M7 и критерии выхода.
- [docs/conventions.md](docs/conventions.md) — стиль кода, Git-процесс, формат контента.
- [docs/build.md](docs/build.md) — сборка, тесты, CI, диагностика.
- [docs/licensing.md](docs/licensing.md) — авторские права, ассеты, товарные знаки.
- [docs/content.md](docs/content.md) — контентный пайплайн и идентификаторы.
- [docs/design/](docs/design/) — игровой дизайн, мир, сеть, SDK.
- [docs/adr/](docs/adr/) — принятые архитектурные решения.

## Участие

См. [CONTRIBUTING.md](CONTRIBUTING.md). Задачи и вехи описаны в
[.github/planning/plan.json](.github/planning/plan.json) и публикуются в GitHub Issues.

## Ссылки

- Репозиторий: https://github.com/ToshiNamura/Tessaria
- Задачи: https://github.com/ToshiNamura/Tessaria/issues
- Обсуждение решений: [docs/adr/](docs/adr/)
- Источники исследования: [docs/sources.md](docs/sources.md)

## Лицензия

Код — [BSD 3-Clause](LICENSE). Игровые ассеты — CC BY-SA 4.0, если рядом с файлом не
указано иное.
