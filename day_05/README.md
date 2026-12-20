# День 5. CoinQuest

На пятом этапе я сделала 2D-платформер на Kotlin и libGDX. На уровне нужно собрать пять монет, прыгая по платформам и обходя противника. Камера следует за персонажем вправо и вверх. Для персонажа я добавила анимации ожидания, бега и прыжка, а для игры — звуки, музыку и меню паузы.

Для столкновений я использовала Box2D с фиксированным шагом 1/60 секунды. Кадры спрайтов собрала в атлас. Через State разделила игровой процесс, паузу, победу и поражение. Object Pool позволяет использовать объекты монет повторно при перезапуске.

**Управление.** A и D или стрелки — движение, пробел — прыжок, Esc — пауза.

| Что открыть | Что там находится |
| --- | --- |
| [project](project/) | Исходники Kotlin и ресурсы игры |
| [BUILD.md](BUILD.md) | Инструкция по запуску и сборке |
| [report.md](report.md) | Результаты проверок |
| [CoinQuest-demo.mp4](CoinQuest-demo.mp4) | Видео прохождения, 32 секунды |

## Готовые сборки

| Система | Архив |
| --- | --- |
| Windows x64 | [Скачать ZIP](https://github.com/yrslava777-byte/game-practice/releases/download/builds-05/CoinQuest-winX64.zip) |
| Linux x64 | [Скачать ZIP](https://github.com/yrslava777-byte/game-practice/releases/download/builds-05/CoinQuest-linuxX64.zip) |
| macOS Apple Silicon | [Скачать ZIP](https://github.com/yrslava777-byte/game-practice/releases/download/builds-05/CoinQuest-macM1.zip) |
| Java 17+ | [Скачать JAR](https://github.com/yrslava777-byte/game-practice/releases/download/builds-05/CoinQuest-1.0.0.jar) |

![CoinQuest в игре](screenshots/01-gameplay.png)
