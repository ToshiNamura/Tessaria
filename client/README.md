# Client

Клиент: окно, рендер, ввод, интерполяция удалённых игроков. Для одиночной игры
поднимает `Tessaria.Server` в том же процессе через loopback-транспорт.

- Рендер — OpenGL 4.6 через Silk.NET, скрытый за интерфейсами движка
  (`Engine.Platform.IGameWindow`, `Engine.Graphics.IGraphicsDevice`).
- Мир — острова с порталами, чанки 32×32×128.
- Сеть — [docs/design/networking.md](../docs/design/networking.md).

Запуск с авто-закрытием для проверки без человека:

```powershell
dotnet run --project client\Tessaria.Client -- --smoke
```
