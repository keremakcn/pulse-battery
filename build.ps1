[CmdletBinding()]
param([switch]$Package)

$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$refs = @('System.dll','System.Core.dll','System.Xml.dll','System.Management.dll','System.Drawing.dll','System.Windows.Forms.dll','System.Xaml.dll','WPF\WindowsBase.dll','WPF\PresentationCore.dll','WPF\PresentationFramework.dll') | ForEach-Object { '/reference:' + (Join-Path $framework $_) }
& (Join-Path $framework 'csc.exe') /nologo /target:winexe /optimize+ /platform:anycpu ("/win32icon:" + (Join-Path $PSScriptRoot 'assets\Pulse.ico')) ("/resource:" + (Join-Path $PSScriptRoot 'assets\Pulse.ico') + ',Pulse.ico') ("/out:" + (Join-Path $PSScriptRoot 'Pulse.exe')) ("/resource:" + (Join-Path $PSScriptRoot 'Widget.xaml') + ',Widget.xaml') $refs (Join-Path $PSScriptRoot 'Pulse.cs') (Join-Path $PSScriptRoot 'AssemblyInfo.cs') (Join-Path $PSScriptRoot 'Localization.cs') (Join-Path $PSScriptRoot 'Standby.cs') (Join-Path $PSScriptRoot 'StandbyTests.cs') (Join-Path $PSScriptRoot 'Learning.cs') (Join-Path $PSScriptRoot 'LearningTests.cs') (Join-Path $PSScriptRoot 'History.cs') (Join-Path $PSScriptRoot 'HistoryTests.cs') (Join-Path $PSScriptRoot 'NativeBattery.cs') (Join-Path $PSScriptRoot 'V2Tests.cs') (Join-Path $PSScriptRoot 'HardwareProtocol.cs') (Join-Path $PSScriptRoot 'HardwarePanel.cs')
if ($LASTEXITCODE -ne 0) { throw 'Build failed / Derleme başarısız.' }
& (Join-Path $framework 'csc.exe') /nologo /target:exe /optimize+ /platform:anycpu ("/out:" + (Join-Path $PSScriptRoot 'sensors\Pulse.Sensors.exe')) ("/reference:" + (Join-Path $PSScriptRoot 'sensors\LibreHardwareMonitorLib.dll')) /reference:System.dll /reference:System.Core.dll /reference:System.Management.dll (Join-Path $PSScriptRoot 'HardwareProtocol.cs') (Join-Path $PSScriptRoot 'SensorHost.cs')
if ($LASTEXITCODE -ne 0) { throw 'Sensor build failed.' }

if ($Package) {
    $sensorRoot = Join-Path $PSScriptRoot 'sensors'
    $sensorFiles = [ordered]@{}
    foreach ($line in Get-Content -LiteralPath (Join-Path $sensorRoot 'SHA256.txt')) {
        if ($line -cnotmatch '^([a-fA-F0-9]{64})  ([a-zA-Z0-9._-]+\.(dll|config))$') {
            throw "Invalid sensor checksum entry: $line"
        }
        $expected = $Matches[1]
        $name = $Matches[2]
        $asset = Join-Path $sensorRoot $name
        if ((Get-FileHash -LiteralPath $asset -Algorithm SHA256).Hash -ne $expected) {
            throw "Sensor checksum mismatch: $name"
        }
        $sensorFiles.Add($name, $expected)
    }
    $helper = 'Pulse.Sensors.exe'
    $sensorFiles.Add($helper, (Get-FileHash -LiteralPath (Join-Path $sensorRoot $helper) -Algorithm SHA256).Hash.ToLowerInvariant())

    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    $destination = Join-Path $PSScriptRoot 'Pulse.zip'
    $temporary = "$destination.$([Guid]::NewGuid().ToString('N')).tmp"
    try {
        $archive = [IO.Compression.ZipFile]::Open($temporary, [IO.Compression.ZipArchiveMode]::Create)
        try {
            foreach ($name in @('Pulse.exe', 'CHANGELOG.md', 'THIRD-PARTY.md')) {
                [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, (Join-Path $PSScriptRoot $name), $name)
            }
            foreach ($name in $sensorFiles.Keys) {
                [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, (Join-Path $sensorRoot $name), "sensors/$name")
            }
            foreach ($license in Get-ChildItem -LiteralPath (Join-Path $sensorRoot 'licenses') -File) {
                [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $license.FullName, "sensors/licenses/$($license.Name)")
            }
            $checksums = [IO.StreamWriter]::new($archive.CreateEntry('sensors/SHA256.txt').Open())
            try {
                foreach ($name in $sensorFiles.Keys) { $checksums.WriteLine("$($sensorFiles[$name])  $name") }
            } finally { $checksums.Dispose() }
        } finally { $archive.Dispose() }
        if (Test-Path -LiteralPath $destination) {
            [IO.File]::Replace($temporary, $destination, [System.Management.Automation.Language.NullString]::Value)
        } else {
            [IO.File]::Move($temporary, $destination)
        }
    } finally {
        if (Test-Path -LiteralPath $temporary) { Remove-Item -LiteralPath $temporary }
    }
    Write-Output $destination
}
