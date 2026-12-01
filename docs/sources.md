# Источники исследования

Документ для участников и агентов: где брать факты об игре, которая вдохновляет
проект, и как их использовать законно.

## Правила использования

1. **Факты и числа можно брать.** Механики, правила, значения баланса и списки
   сущностей — идеи и факты, которые авторским правом не охраняются.
2. **Формулировки — только свои.** Тексты вики распространяются по CC BY-SA;
   пересказываем своими словами, дословно не копируем. Исследовательские выжимки —
   в [research/](research/).
3. **Ассеты и файлы не трогаем.** Никаких `.tfa`/`.tfi`, текстур, моделей, звуков и
   любых файлов из установки игры. См. [licensing.md](licensing.md).
4. **Названия и торговые марки не копируем.** Игра названа ниже только как источник
   исследования (nominative use); её названия классов, предметов и миров в наш
   контент не переносятся.

## Объект исследования

Проект изучает игровой жанр на примере **Trove** (воксельная MMO, издатель gamigo /
Trion Worlds) через публичные вики и гайды. Это источник идей, а не материалов.

## Основные страницы

| Тема | Страница |
|---|---|
| Обзор игры | [Trove](https://trove.fandom.com/wiki/Trove) |
| Мобы и боссы | [Bestiary](https://trove.fandom.com/wiki/Bestiary) |
| Биомы | [Biome](https://trove.fandom.com/wiki/Biome) |
| Классы | [Class](https://trove.fandom.com/wiki/Class) |
| Ресурсы | [Resource](https://trove.fandom.com/wiki/Resource) |
| Экипировка | [Equipment](https://trove.fandom.com/wiki/Equipment) |
| Маунты | [Mount](https://trove.fandom.com/wiki/Mount) |
| Драконы | [Dragon](https://trove.fandom.com/wiki/Dragon) |
| Лодки | [Boat](https://trove.fandom.com/wiki/Boat) |
| Маг-райдеры | [Mag Rider](https://trove.fandom.com/wiki/Mag_Rider) |
| Крылья | [Wings](https://trove.fandom.com/wiki/Wings) |
| Аллаи | [Ally](https://trove.fandom.com/wiki/Ally) |
| Квесты | [Quests](https://trove.fandom.com/wiki/Quests) |
| Оружие | [Weapons](https://trove.fandom.com/wiki/Weapons) |
| Гемы | [Gem](https://trove.fandom.com/wiki/Gem) |
| Миры | [Worlds](https://trove.fandom.com/wiki/Worlds) |
| PvP-арена | [Battle Arena](https://trove.fandom.com/wiki/Battle_Arena) |
| Команды | [Commands](https://trove.fandom.com/wiki/Commands) |
| Гайды | [Trove Wiki:Guides](https://trove.fandom.com/wiki/Trove_Wiki:Guides) |
| Патчи | [Category:Patches](https://trove.fandom.com/wiki/Category:Patches) |

Список не закрыт: внутри страниц есть ссылки на смежные темы (данжи, Shadow Tower,
события и т. д.) — их можно и нужно добавлять.

## Технический доступ

Страницы Fandom отдают HTTP 403 ботам и скриптам, но **MediaWiki API открыт**:

```
https://trove.fandom.com/api.php?action=parse&page=<Page>&prop=wikitext&format=json&formatversion=2
```

Для выгрузки используется [scripts/fetch-wiki.ps1](../../scripts/fetch-wiki.ps1):
файлы сохраняются в git-ignored каталог `research-raw/`. **Сырой wikitext в
репозиторий не коммитится** — он защищён CC BY-SA; в репозиторий попадают только
собственные выжимки из [research/](research/).

## Куда попадают факты

1. `docs/research/` — выжимки по темам со ссылками на источники и разделом
   «Что это значит для Tessaria».
2. `docs/design/` — собственное игровое видение, опирающееся на выжимки.
3. `content/` — TOML-контент с собственными названиями и значениями.
