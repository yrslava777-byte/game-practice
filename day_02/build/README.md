# Сборка и запуск

1. Установите .NET SDK 8 и Godot 4.5 .NET.
2. В Godot Project Manager нажмите **Import** и выберите [project.godot](../project/project.godot).
3. Дождитесь импорта ресурсов, нажмите **Build**, затем **F5**. Управление стрелками. В главном меню нажмите **Start Game**.

Чтобы собрать C#-код через терминал, из папки дня выполните `dotnet build project/DodgeTheCreeps.csproj`. На macOS можно запустить `build.command`, если команда `dotnet` доступна в Terminal.

Для экспорта установите шаблоны Godot 4.5 .NET. В меню **Проект → Экспорт** выберите Windows или Linux и укажите папку для сохранения сборки.
