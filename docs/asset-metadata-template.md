# Шаблон метаданных ассета

Каждый ассет в репозитории сопровождается файлом метаданных. Имя — рядом с ассетом:
для `textures/stone.png` — `textures/stone.asset.toml`.

```toml
id = "tessaria:texture/stone"
kind = "texture"
source = "original"
author = "Tessaria contributors"
license = "CC BY-SA 4.0"
# Ссылка на исходник, если материал сторонний и совместимо лицензирован:
# sourceUrl = "https://example.com/stone.png"
```

Правила заполнения:

- `id` — `ContentId` ассета (обязательно).
- `kind` — категория: `texture`, `model`, `sound`, `music`, `font`, `shader`.
- `source` — `original` (создано участником проекта) или `third-party`.
- Для `third-party` обязательны `author`, `license` и `sourceUrl`; лицензия должна
  быть совместима с CC BY-SA 4.0.
- Файлы чужих игр (`.tfa`, `.tfi`, извлечённые текстуры, модели и звуки) запрещены
  в любом виде — см. [licensing.md](licensing.md).

Проверка метаданных включается в контентный пайплайн в M1 (команда `validate`).
