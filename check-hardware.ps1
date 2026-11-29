$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$refs = @('System.Xaml.dll','WPF\PresentationFramework.dll','WPF\PresentationCore.dll','WPF\WindowsBase.dll') | ForEach-Object { '/reference:' + (Join-Path $framework $_) }
& (Join-Path $framework 'csc.exe') /nologo /target:exe ("/out:" + (Join-Path $PSScriptRoot 'HardwareTests.exe')) ("/reference:" + (Join-Path $PSScriptRoot 'Pulse.exe')) $refs (Join-Path $PSScriptRoot 'HardwareTests.cs')
if ($LASTEXITCODE -ne 0) { throw 'Test build failed.' }
$process = Start-Process (Join-Path $PSScriptRoot 'HardwareTests.exe') -WorkingDirectory $PSScriptRoot -WindowStyle Hidden -Wait -PassThru
Get-Content (Join-Path $PSScriptRoot 'hardware-test-result.txt')
if ($process.ExitCode -ne 0) { throw 'Hardware tests failed.' }
