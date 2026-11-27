# Link Cleaner

[English](README.en.md)

Link Cleaner — утилита для Windows, которая удаляет распространённые метки отслеживания из ссылок перед отправкой. Работает локально, без аккаунта и интернета.

![Окно Link Cleaner после удаления рекламных меток](docs/screenshot.png)

Вставьте полную ссылку, нажмите **Очистить ссылку**, затем **Копировать**. Утилита покажет удалённые метки. Остальные параметры и фрагмент после `#` сохраняются.

## Сборка и запуск

Требуются Windows и .NET Framework 4.8. Откройте PowerShell в папке проекта:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Test
.\dist\LinkCleaner.exe
```

Флаг `-Test` запускает тесты обработки ссылок и проверку окна.
