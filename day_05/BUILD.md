# Сборка и запуск

## Готовые сборки

Скачайте архив для своей системы из [README](README.md#готовые-сборки) и распакуйте его целиком. Java уже входит в сборку.

| Система | Как запустить |
| --- | --- |
| Windows x64 | Откройте `CoinQuest.exe` |
| Linux x64 | В распакованной папке выполните `./CoinQuest`. Если нужно право на запуск, выполните `chmod +x CoinQuest` |
| macOS Apple Silicon | Откройте `CoinQuest.app` |

## Запуск из исходников

1. Установите **JDK 17**.
2. Откройте папку [project](project/) в IntelliJ IDEA как проект Gradle.
3. В панели Gradle запустите **lwjgl3 → Tasks → application → run**.

Из терминала в папке `project` запустите `./gradlew lwjgl3:run`. В Windows выполните `gradlew.bat lwjgl3:run`. Для сборки JAR используйте задачу `lwjgl3:jar`. Файл появится в `lwjgl3/build/libs`.

**Управление.** A и D или стрелки — движение, пробел — прыжок, Esc — пауза.
