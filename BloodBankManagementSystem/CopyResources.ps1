# Copy Resources to Build Directory
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Blood Bank Management System" -ForegroundColor Cyan
Write-Host "Resource Copy Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Create Resources directory in Debug folder
$debugPath = "bin\Debug\Resources\Images"
Write-Host "Creating directory: $debugPath" -ForegroundColor Yellow

if (!(Test-Path $debugPath)) {
    New-Item -Path $debugPath -ItemType Directory -Force | Out-Null
    Write-Host "✓ Directory created" -ForegroundColor Green
} else {
    Write-Host "✓ Directory already exists" -ForegroundColor Green
}

# Copy all images
Write-Host ""
Write-Host "Copying image files..." -ForegroundColor Yellow

$sourceImages = "Resources\Images\*.png"
$imageCount = (Get-ChildItem $sourceImages).Count

Copy-Item -Path $sourceImages -Destination $debugPath -Force

Write-Host "✓ Copied $imageCount image files" -ForegroundColor Green

# List copied files
Write-Host ""
Write-Host "Files in build directory:" -ForegroundColor Cyan
Get-ChildItem $debugPath | ForEach-Object {
    Write-Host "  - $($_.Name)" -ForegroundColor White
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "✓ Resources copied successfully!" -ForegroundColor Green
Write-Host "You can now run the application." -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
