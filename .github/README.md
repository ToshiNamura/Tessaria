# Метаданные GitHub

| Путь | Назначение |
|---|---|
| [workflows/ci.yml](workflows/ci.yml) | Сборка и тесты на Windows и Linux |
| [planning/plan.json](planning/plan.json) | Единый источник вех, меток и задач |
| [ISSUE_TEMPLATE/](ISSUE_TEMPLATE/) | Формы для дефектов и предложений |
| [PULL_REQUEST_TEMPLATE.md](PULL_REQUEST_TEMPLATE.md) | Чек-лист PR, включая права на материалы |
| [dependabot.yml](dependabot.yml) | Обновление NuGet-пакетов и Actions |

Задачи и вехи не создаются вручную: их состав описан в `planning/plan.json`, а импорт
выполняет `scripts/publish-github.ps1`. Так план остаётся в репозитории и ревьюится как
код.
