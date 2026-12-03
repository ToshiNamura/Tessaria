# Планирование: Issues и Milestones

## Состояние

Репозиторий опубликован: **https://github.com/ToshiNamura/Tessaria** (public).
Ветка `main` защищена: прямые push запрещены, изменения попадают только через
pull request с зелёными CI-чеками (Windows + Ubuntu). Включены secret scanning и
push protection.

## Источник истины

План задач хранится в [`.github/planning/plan.json`](../../.github/planning/plan.json):

- `labels` — метки проекта с цветами и описаниями;
- `milestones` — вехи M0–M7 с описанием и списком задач;
- каждая задача содержит `title`, `labels` и `body` (массив строк).

Файл можно править вручную и ревьюить в PR. Человекочитаемая сводка вех — в
[roadmap.md](../roadmap.md).

## Публикация в GitHub

```powershell
# Посмотреть, что будет создано
powershell -ExecutionPolicy Bypass -File .\scripts\publish-github.ps1 -DryRun

# Создать репозиторий (приватный), метки, вехи и задачи
powershell -ExecutionPolicy Bypass -File .\scripts\publish-github.ps1 -CreateRepository

# Обновить метки и добавить новые задачи в существующий репозиторий
powershell -ExecutionPolicy Bypass -File .\scripts\publish-github.ps1
```

Скрипт идемпотентен: существующие вехи и задачи с тем же названием пропускаются,
метки обновляются флагом `--force`. Требуется авторизованный `gh` с правами на
создание репозитория и задач.

## Правила именования

- Метки: `area:*` (компонент), `type:*` (вид работы), `priority:*`, `good first issue`.
- Название задачи начинается с сути, без номера вехи: веху задаёт поле `milestone`.
- Критерий готовности формулируется в разделе «Готово, когда» тела задачи.

## Как добавить задачу

1. Добавьте объект в `milestones[].issues` нужной вехи в `plan.json`.
2. Убедитесь, что метки есть в `labels`.
3. Запустите скрипт публикации (без `-CreateRepository`).
4. При изменении объёма вехи обновите [roadmap.md](../roadmap.md).

## Открытые вопросы

Решения, влияющие на архитектуру, не становятся задачами «на подумать»: под них
заводится ADR со статусом `Proposed` и задача на принятие решения.

- ADR-0009 «Avalonia для SDK Studio» — подтверждается в M7.
- ADR-0010 «Собственный протокол поверх UDP» — подтверждается нагрузочным прототипом
  в M3.
