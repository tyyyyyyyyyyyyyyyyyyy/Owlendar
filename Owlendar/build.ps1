param([switch]$Test,[switch]$Preview)
$ErrorActionPreference = "Stop"
Set-Location -LiteralPath $PSScriptRoot
$framework = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319"
$refs = @("WPF\PresentationCore","WPF\WindowsBase","WPF\PresentationFramework","System.Xaml","System.Security","System.Web.Extensions","System.Drawing","Accessibility","System.Xml","System.Core","System","System.Windows.Forms")
$opts = @("/nologo","/codepage:65001","/optimize+","/platform:anycpu","/win32manifest:studio.manifest")
foreach ($name in $refs) { $opts += "/reference:$framework\$name.dll" }
if (Test-Path -LiteralPath "owl.ico") { $opts += "/win32icon:owl.ico" }
if ($Preview) { $opts += "/target:exe","/define:CHECK","/out:Preview.exe" }
elseif ($Test) { $opts += "/target:exe","/define:CHECK","/out:Check.exe" }
else { $opts += "/target:winexe","/out:OwlendarFestival-4.9.exe" }
$sources = @(Get-ChildItem -LiteralPath ".\src" -File -Filter "*.cs" | Sort-Object Name | ForEach-Object { "src\" + $_.Name })
if ($Test -or $Preview) {
    $sources += @(Get-ChildItem -LiteralPath ".\tests" -File -Filter "*.cs" | Sort-Object Name | ForEach-Object { "tests\" + $_.Name })
}
if (-not (Test-Path -LiteralPath "$framework\csc.exe")) { throw "The 64-bit .NET Framework compiler is missing." }
& "$framework\csc.exe" @opts @sources
if ($LASTEXITCODE -ne 0) { throw "Build failed." }
