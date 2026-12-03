# Контент и идентификаторы

## Принципы

- Контент — данные, а не код: описывается в TOML и загружается движком.
- Один файл — одна сущность. Имя файла совпадает с последним сегментом
  идентификатора.
- Все ссылки между сущностями — через `ContentId`, а не через пути файлов.
- Тексты интерфейса хранятся отдельно; в контенте только ключи локализации.

## Идентификаторы

Формат: `namespace:path`.

```
tessaria:block/stone
tessaria:biome/meadow
tessaria:world/hub
community:biome/crystal_caves
```

Правила (реализованы в
[ContentId.cs](../sdk/Tessaria.Sdk.Contracts/Content/ContentId.cs)):

- namespace и каждый сегмент пути начинаются со строчной латинской буквы или цифры;
- допустимы строчные латинские буквы, цифры, `_`, `-`, `.`;
- сегменты разделяются `/`, пустые сегменты запрещены;
- максимальная длина — 128 символов;
- ядро игры использует namespace `tessaria`, моды — собственный.

## Структура каталога

```
content/
  core/
    blocks/    stone.toml, grass.toml, dirt.toml
    biomes/    meadow.toml
    worlds/    hub.toml
    classes/   (M4)
    mobs/      (M4)
    items/     (M5)
    loot/      (M4)
```

Каталоги модов располагаются рядом: `content/<mod-id>/...` при сохранении namespace.

## Схема v1

Схема реализована загрузчиком `TomlContentLoader` в `Tessaria.Sdk.Contracts`
([TomlContentLoader.cs](../sdk/Tessaria.Sdk.Contracts/Content/TomlContentLoader.cs)):
обязательные поля, диапазоны и формат `ContentId` проверяются при загрузке, ошибки
указывают файл и строку. Неизвестные поля игнорируются — схема расширяется без поломки
старых файлов.

Блок:

```toml
id = "tessaria:block/stone"
displayNameKey = "block.stone.name"
hardness = 1.5
opaque = true
texture = "tessaria:texture/stone"
```

Биом:

```toml
id = "tessaria:biome/meadow"
displayNameKey = "biome.meadow.name"
surfaceBlock = "tessaria:block/grass"
subsurfaceBlock = "tessaria:block/dirt"
stoneBlock = "tessaria:block/stone"
treeDensity = 0.02
```

Мир:

```toml
id = "tessaria:world/hub"
displayNameKey = "world.hub.name"
kind = "hub"
sizeInChunks = [4, 4]
biomes = ["tessaria:biome/meadow"]
```

Схемы уточняются в M1–M2; каждое изменение фиксируется задачей с меткой
`area:content` и обновлением этого документа.

## Проверка и упаковка

1. `dotnet run --project sdk\Tessaria.Sdk.Cli -- validate content` — проверка
   идентификаторов, обязательных полей и ссылок между сущностями. Работает с M0;
   код завершения 1 при любой ошибке.
2. Ассеты упаковываются в архив `.tpa` (см. [design/assets.md](design/assets.md)):
   - `dotnet run --project sdk\Tessaria.Sdk.Cli -- pack content -o game.tpa` (M1);
   - `unpack`, `list`, `verify` — для отладки и проверки целостности (M1).
3. Контент-паки (M7) — тот же контейнер с внешним манифестом: id, версия,
   зависимости, хэши, опциональная подпись.

## Требования к ассетам

- Только собственные или совместимо лицензированные материалы.
- Файл ассета сопровождается метаданными: автор, лицензия, источник.
- Запрещены извлечённые файлы `.tfa`/`.tfi` и любые материалы чужих игр.
