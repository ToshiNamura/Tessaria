# Движок

Единый API над внешними зависимостями: окно и ввод (Silk.NET), графика (OpenGL 4.6),
звук, ECS, время, логирование, ассеты и сеть.

Границы и слои описаны в [docs/architecture.md](../docs/architecture.md), решения — в
[docs/adr/](../docs/adr/). Игровой код не обращается к Silk.NET напрямую.

## Реализовано (M0)

- `Tessaria.Engine.Logging` — структурированный журнал: `GameLogger` с уровнями,
  плейсхолдерами `{Key}` и маскированием секретных значений, приёмники через
  `ILogSink` (`ConsoleLogSink` — консоль).
- `Tessaria.Engine.App.AppHost` — композиционный корень на
  `Microsoft.Extensions.Hosting`: конфигурация (appsettings + переменные окружения +
  аргументы), регистрация логирования, корректное завершение по Ctrl+C. Server,
  Client и Launcher запускаются через него.

Окно, ввод и графика появятся в вехе M1.
