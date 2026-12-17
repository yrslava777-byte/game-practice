# Сборка и запуск

1. Для Windows, Linux или macOS установите .NET SDK 8 и Godot 4.5 .NET для своей системы.
2. В Godot Project Manager нажмите **Import** и выберите [project.godot](../project/project.godot).
3. Дождитесь импорта ресурсов, нажмите **Build**, затем **F5**. Управление стрелками. В главном меню нажмите **Start Game**.

Команда сборки одинакова для PowerShell в Windows, терминала Linux и Terminal в macOS. Выполните её из папки дня:

```sh
dotnet build project/DodgeTheCreeps.csproj
```

Эта команда собирает C#-код. Чтобы запустить игру, откройте проект в Godot и нажмите **F5**. Файл `build.command` — дополнительный способ вызвать ту же команду на macOS.

Для отдельной сборки установите шаблоны экспорта Godot 4.5 .NET. В меню **Проект → Экспорт** выберите профиль **Windows Desktop** или **Linux**, затем нажмите **Экспорт проекта**. Создайте папку для результата и сохраняйте все полученные файлы вместе. На Windows запустите `DodgeTheCreeps.exe`. На Linux запустите `DodgeTheCreeps.x86_64`. Если у файла нет права на запуск, выполните `chmod +x DodgeTheCreeps.x86_64`.
