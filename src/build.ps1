param(
    [string]$OutExe = "",
    [string]$DepsDir = ""
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$srcDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Split-Path -Parent $srcDir
$objDir = Join-Path $srcDir "obj"
$depsCacheDir = Join-Path $objDir "deps"
New-Item -ItemType Directory -Force -Path $depsCacheDir | Out-Null

function Resolve-DependencyFile($fileName) {
    $candidates = @()
    if (-not [string]::IsNullOrWhiteSpace($DepsDir)) {
        $candidates += (Join-Path $DepsDir $fileName)
    }
    $candidates += (Join-Path $rootDir $fileName)

    foreach ($c in $candidates) {
        if (Test-Path $c) { return $c }
    }

    $pkgDir = Join-Path $rootDir "packages"
    if (Test-Path $pkgDir) {
        $found = Get-ChildItem $pkgDir -Recurse -Filter $fileName -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -match "net4|netstandard2|runtimes|win-" } |
            Select-Object -First 1 -ExpandProperty FullName
        if ($found) { return $found }
    }

    throw "未找到依赖文件：$fileName（请确保文件位于根目录或 packages 目录中）。"
}

function Compress-ToGZip($srcPath, $destPath) {
    $raw = [System.IO.File]::ReadAllBytes($srcPath)
    $fs = New-Object System.IO.FileStream($destPath, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write)
    $gz = New-Object System.IO.Compression.GZipStream($fs, [System.IO.Compression.CompressionLevel]::Optimal)
    $gz.Write($raw, 0, $raw.Length)
    $gz.Close()
    $fs.Close()
}

function Update-LogoAssetsFromSource($sourceLogoPath, $cleanPngPath, $icoOutPath, $magickCorePath, $magickAnyCpuPath) {
    $srcBmp = [System.Drawing.Bitmap]::FromFile($sourceLogoPath)
    try {
        $minX = $srcBmp.Width; $minY = $srcBmp.Height; $maxX = 0; $maxY = 0
        for ($y = 0; $y -lt $srcBmp.Height; $y++) {
            for ($x = 0; $x -lt $srcBmp.Width; $x++) {
                $c = $srcBmp.GetPixel($x, $y)
                if ($c.R -lt 235 -or $c.G -lt 235 -or $c.B -lt 235) {
                    if ($x -lt $minX) { $minX = $x }
                    if ($y -lt $minY) { $minY = $y }
                    if ($x -gt $maxX) { $maxX = $x }
                    if ($y -gt $maxY) { $maxY = $y }
                }
            }
        }

        $cx = ($minX + $maxX) / 2.0
        $cy = ($minY + $maxY) / 2.0
        $r = ([Math]::Min($maxX - $minX, $maxY - $minY) / 2.0) - 0.9
        $diameter = [float](2.0 * $r)

        $outSize = 256
        $pad = 6.0
        $dstRect = New-Object System.Drawing.RectangleF([float]$pad, [float]$pad, [float]($outSize - 2 * $pad), [float]($outSize - 2 * $pad))
        $srcRect = New-Object System.Drawing.RectangleF([float]($cx - $r), [float]($cy - $r), $diameter, $diameter)

        $tmpBmp = New-Object System.Drawing.Bitmap($outSize, $outSize, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        $tg = [System.Drawing.Graphics]::FromImage($tmpBmp)
        $tg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $tg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
        $tg.DrawImage($srcBmp, $dstRect, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
        $tg.Dispose()

        $outBmp = New-Object System.Drawing.Bitmap($outSize, $outSize, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        $g = [System.Drawing.Graphics]::FromImage($outBmp)
        $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
        $g.Clear([System.Drawing.Color]::Transparent)
        $brush = New-Object System.Drawing.TextureBrush($tmpBmp)
        $g.FillEllipse($brush, $dstRect)
        $brush.Dispose()
        $g.Dispose()
        $tmpBmp.Dispose()

        $outBmp.Save($cleanPngPath, [System.Drawing.Imaging.ImageFormat]::Png)
        $outBmp.Dispose()
    }
    finally {
        $srcBmp.Dispose()
    }

    Add-Type -Path $magickCorePath
    Add-Type -Path $magickAnyCpuPath
    $mi = New-Object ImageMagick.MagickImage($cleanPngPath)
    $col = New-Object ImageMagick.MagickImageCollection
    try {
        foreach ($sz in @(16, 24, 32, 48, 64, 128, 256)) {
            $clone = $mi.Clone()
            $clone.FilterType = [ImageMagick.FilterType]::Lanczos
            $clone.Resize($sz, $sz)
            $col.Add($clone)
        }
        $col.Write($icoOutPath, [ImageMagick.MagickFormat]::Ico)
    }
    finally {
        $col.Dispose()
        $mi.Dispose()
    }
}

$magickCorePath = Resolve-DependencyFile "Magick.NET.Core.dll"
$magickAnyCpuPath = Resolve-DependencyFile "Magick.NET-Q8-AnyCPU.dll"
$nativeX64Path = Resolve-DependencyFile "Magick.Native-Q8-x64.dll"
$nativeX86Path = Resolve-DependencyFile "Magick.Native-Q8-x86.dll"
$nativeArm64Path = Resolve-DependencyFile "Magick.Native-Q8-arm64.dll"

$icoPath = Join-Path $srcDir "app.ico"
$logoPath = Join-Path $srcDir "logo_clean.png"
$rootLogoPng = Join-Path $rootDir "logo.png"
if (Test-Path $rootLogoPng) {
    Update-LogoAssetsFromSource $rootLogoPng $logoPath $icoPath $magickCorePath $magickAnyCpuPath
}

$manifestPath = Join-Path $srcDir "app.manifest"
$resPath = Join-Path $objDir "img2webp.MainFrm.resources"

$icon = New-Object System.Drawing.Icon($icoPath)
$logoImg = [System.Drawing.Image]::FromFile($logoPath)
$rw = New-Object System.Resources.ResourceWriter($resPath)
$rw.AddResource('$this.Icon', $icon)
$rw.AddResource('logoHeader', $logoImg)
$rw.Generate()
$rw.Close()
$icon.Dispose()
$logoImg.Dispose()

$embeddedFiles = @(
    @{ Name = "Magick.NET.Core.dll"; Path = $magickCorePath },
    @{ Name = "Magick.NET-Q8-AnyCPU.dll"; Path = $magickAnyCpuPath },
    @{ Name = "Magick.Native-Q8-x64.dll"; Path = $nativeX64Path },
    @{ Name = "Magick.Native-Q8-x86.dll"; Path = $nativeX86Path },
    @{ Name = "Magick.Native-Q8-arm64.dll"; Path = $nativeArm64Path }
)

$resourceArgs = @("/resource:$resPath,img2webp.MainFrm.resources")
foreach ($item in $embeddedFiles) {
    $gzPath = Join-Path $depsCacheDir ($item.Name + ".gz")
    Compress-ToGZip $item.Path $gzPath
    $resourceArgs += "/resource:$gzPath,img2webp.deps.$($item.Name).gz"
}

$csc = Get-ChildItem "C:\Windows\Microsoft.NET\Framework64" -Recurse -Filter "csc.exe" |
    Sort-Object FullName -Descending |
    Select-Object -First 1 -ExpandProperty FullName

if (-not $csc) {
    throw "未找到 .NET Framework csc.exe 编译器。"
}

$netstandard = Join-Path (Split-Path -Parent $csc) "netstandard.dll"
if ([string]::IsNullOrWhiteSpace($OutExe)) {
    $OutExe = Join-Path $rootDir "img2webp.exe"
}

$args = @(
    "/nologo",
    "/target:winexe",
    "/platform:anycpu",
    "/optimize+",
    "/debug:pdbonly",
    "/utf8output",
    "/win32icon:$icoPath",
    "/win32manifest:$manifestPath"
) + $resourceArgs + @(
    "/reference:$netstandard",
    "/reference:System.dll",
    "/reference:System.Core.dll",
    "/reference:System.Drawing.dll",
    "/reference:System.Windows.Forms.dll",
    "/reference:$magickCorePath",
    "/reference:$magickAnyCpuPath",
    "/out:$OutExe",
    (Join-Path $srcDir "Program.cs"),
    (Join-Path $srcDir "RuntimeGuard.cs"),
    (Join-Path $srcDir "EmbeddedDependencyLoader.cs"),
    (Join-Path $srcDir "MainFrm.cs"),
    (Join-Path $srcDir "MainFrm.Designer.cs"),
    (Join-Path $srcDir "DangerConfirmDialog.cs"),
    (Join-Path $srcDir "ModernControls.cs"),
    (Join-Path $srcDir "ImageConverterService.cs"),
    (Join-Path $srcDir "Properties\AssemblyInfo.cs")
)

& $csc @args
if ($LASTEXITCODE -ne 0) {
    throw "编译失败，退出码：$LASTEXITCODE"
}

Remove-Item $objDir -Recurse -Force -ErrorAction SilentlyContinue
$sizeMb = [Math]::Round((Get-Item $OutExe).Length / 1MB, 2)
Write-Host "单文件编译成功：$OutExe ($sizeMb MB)"
