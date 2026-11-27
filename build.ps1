param([switch]$Test)
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $compiler)) { throw '.NET Framework 4.8 is required.' }

Push-Location -LiteralPath $PSScriptRoot
try {
    New-Item -ItemType Directory -Force -Path dist | Out-Null
    $references = '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll'
    & $compiler /nologo /codepage:65001 /target:winexe /out:dist/LinkCleaner.exe @references App.cs Cleaner.cs
    if ($LASTEXITCODE -ne 0) { throw 'Application build failed.' }
    if ($Test) {
        & $compiler /nologo /codepage:65001 /target:exe /main:LinkCleaner.Tests /out:dist/LinkCleaner.Tests.exe @references App.cs Cleaner.cs Tests.cs
        if ($LASTEXITCODE -ne 0) { throw 'Test build failed.' }
        & ./dist/LinkCleaner.Tests.exe
        if ($LASTEXITCODE -ne 0) { throw 'Tests failed.' }
    }
}
finally { Pop-Location }
