# Запуск CoinQuest

## Готовая сборка

Полностью распакуйте архив для своей системы. Оставьте файлы и папки из архива рядом с лаунчером. Java уже входит в сборку.

| Система | Как запустить |
| --- | --- |
| Windows x64 | Откройте `CoinQuest.exe`. |
| Linux x64 | Откройте `CoinQuest` из распакованной папки или выполните `./CoinQuest` в терминале. Если потребуется, добавьте право на запуск через `chmod +x CoinQuest`. |
| macOS Apple Silicon | Откройте `CoinQuest.app` из распакованной папки. |

## JAR

Для запуска JAR установите Java 17 или новее. В терминале из папки с файлом выполните одну из команд.

```sh
# Windows и Linux
java -jar CoinQuest-1.0.0.jar

# macOS
java -XstartOnFirstThread -jar CoinQuest-1.0.0.jar
```

## Из исходников

Откройте папку `project` в IntelliJ IDEA как проект Gradle. Выберите JDK 17 для Gradle. Выберите конфигурацию **CoinQuest** рядом с кнопкой запуска или запустите задачу `lwjgl3:run` в окне Gradle. Для терминала используйте команды ниже.

```sh
./gradlew lwjgl3:run
./gradlew lwjgl3:jar
```

В Windows вместо `./gradlew` используется `gradlew.bat`. JAR появится в папке `lwjgl3/build/libs`.

Для автономных архивов используйте задачи `lwjgl3:packageWinX64`, `lwjgl3:packageLinuxX64` и `lwjgl3:packageMacM1`. Construo подготавливает Java 21 для упаковки, игровые классы рассчитаны на Java 17. Готовые архивы появятся в `lwjgl3/build/construo/dist`.

## Промежуточное упражнение

```sh
./gradlew lwjgl3:spriteExercise
./gradlew lwjgl3:spriteExercise -PcheckSprite
```

Первая команда открывает сцену со спрайтом. Управление стрелками или WASD. Вторая открывает ту же сцену и проверяет расчёт скорости при шагах кадра для 30 и 144 FPS.
