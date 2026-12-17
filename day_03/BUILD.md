# Как собрать и запустить PaperPractice

1. Установите **Unreal Engine 5.5** и **Visual Studio 2022** с пакетом **«Разработка игр на C++»** на Windows x64.
2. В папке `project` нажмите правой кнопкой на `PaperPractice.uproject` и выберите **Generate Visual Studio project files**. Откройте появившийся файл `.sln` и соберите проект с настройками **Development Editor** и **Win64**.
3. Откройте `PaperPractice.uproject` в Unreal Editor. Через **Tools → Execute Python Script** запустите `project/Tools/setup_day03.py`. Скрипт подготовлен для создания ресурсов и карты `Day03`, но его работу в редакторе ещё предстоит проверить.
4. Если карта `Day03` создалась, откройте её и нажмите **Play**. **A/D** или стрелки управляют движением, **пробел** — прыжком.
