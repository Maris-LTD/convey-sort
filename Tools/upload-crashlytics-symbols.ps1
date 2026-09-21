#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Path,
    [ValidateSet('android', 'ios')]
    [string]$Platform = 'android',
    [string]$AppId
)

$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $PSScriptRoot

function Get-AndroidAppId {
    $file = Join-Path $projectRoot 'Assets\StreamingAssets\google-services.json'

    if (-not (Test-Path $file)) {
        throw "Khong tim thay google-services.json tai: $file"
    }

    $json = Get-Content $file -Raw | ConvertFrom-Json

    return $json.client[0].client_info.mobilesdk_app_id
}

function Get-IosAppId {
    $file = Join-Path $projectRoot 'Assets\StreamingAssets\GoogleService-Info.plist'

    if (-not (Test-Path $file)) {
        throw "Khong tim thay GoogleService-Info.plist tai: $file"
    }

    $raw = Get-Content $file -Raw
    $match = [regex]::Match($raw, '<key>GOOGLE_APP_ID</key>\s*<string>([^<]+)</string>')

    if (-not $match.Success) {
        throw "Khong doc duoc GOOGLE_APP_ID tu GoogleService-Info.plist"
    }

    return $match.Groups[1].Value
}

function Find-NewestSymbols {
    param([string]$SearchRoot)

    if ([string]::IsNullOrWhiteSpace($SearchRoot)) {
        $SearchRoot = Join-Path $projectRoot 'Builds'
    }

    if (-not (Test-Path $SearchRoot)) {
        return $null
    }

    $found = Get-ChildItem -Path $SearchRoot -Recurse -Filter '*.symbols.zip' -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    if ($null -eq $found) {
        return $null
    }

    return $found.FullName
}

function Test-FirebaseCli {
    $cmd = Get-Command firebase -ErrorAction SilentlyContinue

    if ($null -eq $cmd) {
        throw "Chua co Firebase CLI. Chay: npm install -g firebase-tools"
    }
}

function Show-AabSymbolStatus {
    param([string]$SymbolsPath)

    $dir = Split-Path -Parent $SymbolsPath
    $aab = Get-ChildItem -Path $dir -Filter '*.aab' -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    if ($null -eq $aab) {
        return
    }

    Add-Type -AssemblyName System.IO.Compression.FileSystem

    $zip = [System.IO.Compression.ZipFile]::OpenRead($aab.FullName)

    try {
        $embedded = $zip.Entries | Where-Object { $_.FullName -like '*debugsymbols*' }

        if ($embedded) {
            Write-Host "[AAB] $($aab.Name): da nhung native debug symbols -> Play Console tu nhan, khong can upload tay." -ForegroundColor Green
        }
        else {
            Write-Host "[AAB] $($aab.Name): KHONG co debug symbols ben trong -> phai upload .symbols.zip thu cong len Play Console." -ForegroundColor Yellow
        }
    }
    finally {
        $zip.Dispose()
    }
}

Test-FirebaseCli

if ([string]::IsNullOrWhiteSpace($AppId)) {
    if ($Platform -eq 'android') {
        $AppId = Get-AndroidAppId
    }
    else {
        $AppId = Get-IosAppId
    }
}

$searchRoot = ''

if (-not [string]::IsNullOrWhiteSpace($Path)) {
    if (-not (Test-Path $Path)) {
        throw "Khong ton tai: $Path"
    }

    if ((Get-Item $Path).PSIsContainer -and $Platform -eq 'android') {
        $searchRoot = $Path
        $Path = ''
    }
}

if ([string]::IsNullOrWhiteSpace($Path)) {
    if ($Platform -eq 'ios') {
        throw "iOS phai truyen -Path tro toi thu muc dSYM (lay tu Xcode Archive)."
    }

    $Path = Find-NewestSymbols -SearchRoot $searchRoot

    if ([string]::IsNullOrWhiteSpace($Path)) {
        throw "Khong tim thay *.symbols.zip. Bat 'Create symbols.zip' trong Build Profiles, hoac truyen -Path tro toi thu muc build."
    }

    Write-Host "Tu dong chon file moi nhat: $Path" -ForegroundColor Cyan
}

if ($Platform -eq 'android') {
    Show-AabSymbolStatus -SymbolsPath $Path
}

Write-Host ""
Write-Host "Platform : $Platform"
Write-Host "App ID   : $AppId"
Write-Host "Symbols  : $Path"
Write-Host ""

& firebase crashlytics:symbols:upload --app=$AppId $Path

if ($LASTEXITCODE -ne 0) {
    throw "Upload that bai (exit $LASTEXITCODE). Neu loi auth thi chay: firebase login"
}

Write-Host ""
Write-Host "Upload xong. Crash xay ra TU GIO tro di se duoc symbolicate; crash cu van giu nguyen hex." -ForegroundColor Green
