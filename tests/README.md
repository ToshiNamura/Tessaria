# Тесты

Проекты модульных тестов на xunit.v3 с запуском через Microsoft.Testing.Platform
(`dotnet test`).

- Один проект на тестируемую сборку: `Tessaria.<Компонент>.Tests`.
- Имена тестов — `Method_Scenario_Expected`.
- Проект обязан быть исполняемым (`OutputType=Exe`) и добавлен в `Tessaria.slnx`,
  иначе CI его не запустит.

Сейчас есть:

- `Tessaria.Engine.Tests` — логирование движка;
- `Tessaria.Sdk.Contracts.Tests` — идентификаторы и загрузчик контента.
