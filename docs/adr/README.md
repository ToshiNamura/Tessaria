# Архитектурные решения (ADR)

ADR фиксирует значимое решение: контекст, само решение и его последствия. Решение
считается действующим, пока не заменено новым ADR.

## Индекс

| Номер | Название | Статус |
|---|---|---|
| [0001](0001-record-architecture-decisions.md) | Вести ADR | Accepted |
| [0002](0002-csharp-dotnet-unified-stack.md) | Единый стек C#/.NET 10 | Accepted |
| [0003](0003-monorepo-slnx-central-packages.md) | Монорепо, .slnx и центральные пакеты | Accepted |
| [0004](0004-opengl-46-via-silknet.md) | OpenGL 4.6 через Silk.NET | Accepted |
| [0005](0005-toml-content-format.md) | TOML как формат контента | Accepted |
| [0006](0006-island-worlds-with-portals.md) | Мир-острова с порталами | Accepted |
| [0007](0007-own-assets-only.md) | Только собственные ассеты | Accepted |
| [0008](0008-xunit-v3-mtp-testing.md) | Тесты: xunit.v3 и Microsoft.Testing.Platform | Accepted |
| [0009](0009-avalonia-for-sdk-studio.md) | Avalonia для SDK Studio | Proposed |
| [0010](0010-own-binary-protocol-over-udp.md) | Собственный протокол поверх UDP | Proposed |
| [0011](0011-asset-archive-format.md) | Формат архива ассетов (.tpa) | Proposed |

## Шаблон

```markdown
# ADR-00NN: Название

- **Статус:** Proposed | Accepted | Superseded by ADR-XXXX | Rejected
- **Дата:** ГГГГ-ММ-ДД

## Контекст

Что вынудило принять решение.

## Решение

Что именно решено.

## Последствия

Что становится проще, что сложнее, какие ограничения появляются.

## Альтернативы

Что рассматривали и почему отказались.
```
