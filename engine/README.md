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

## Реализовано (M1)

- `Tessaria.Engine.Platform` — абстракция окна: `IGameWindow` (события `Load`,
  `Update`, `Render`, `FramebufferResize`, `Closing`), `WindowOptions`, фабрика
  `GameWindow.Create`.
- `Tessaria.Engine.Graphics` — `IGraphicsDevice` (очистка, вьюпорт) и `GlInfo`.
- Реализация на Silk.NET скрыта в `Platform.Silk` и `Graphics.Silk`: окно с
  контекстом OpenGL 4.6 Core; игровой код клиента не ссылается на Silk напрямую.
- Клиент: [ClientGame](../client/Tessaria.Client/ClientGame.cs) открывает окно,
  очищает кадр и логирует версию GL/рендерер/производителя; режим `--smoke`
  закрывает окно после 5 кадров (проверка без участия человека).

Ввод (клавиатура/мышь) появится в следующей задаче M1.
