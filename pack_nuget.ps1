param (
    [string]$Version = "1.0.0",
    [string]$Configuration = "Release",
    [string]$OutputDir = "./nupkgs"
)

Write-Host "Starting NuGet packaging, Version: $Version" -ForegroundColor Cyan
dotnet pack SeanOne.Alchemy.csproj -c $Configuration -o $OutputDir -p:Version=$Version
Write-Host "NuGet packaging finished, Version: $Version" -ForegroundColor Green
