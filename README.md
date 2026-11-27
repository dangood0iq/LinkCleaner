# Link Cleaner

[Русский](README.ru.md)

Link Cleaner is a small Windows utility that removes common tracking parameters from a URL before you share it. It runs locally and works offline.

![Link Cleaner showing a URL before and after removing utm_source and fbclid](docs/screenshot.png)

| Before | After |
| --- | --- |
| `https://example.com/article?id=42&utm_source=chat&fbclid=abc#comments` | `https://example.com/article?id=42#comments` |

Paste one complete HTTP or HTTPS URL, click **Очистить ссылку** (Clean link), then **Копировать** (Copy). The current interface is in Russian.

The app lists the parameters it removes, including `utm_*`, `fbclid`, and `gclid`. It preserves other parameters, their order, and the URL fragment. URLs with recognized signature parameters stay intact.

## Build and run

Requires Windows and .NET Framework 4.8. Open PowerShell in the repository folder:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Test
.\dist\LinkCleaner.exe
```

Use `-Test` to run the URL parsing tests and a smoke test of the desktop window. The project uses C# and Windows Forms and has no third-party dependencies.
