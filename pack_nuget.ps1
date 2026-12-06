param (
    [string]$Version = "1.0.0",
    [string]$Configuration = "Release",
    [string]$OutputDir = "./nupkgs"
)

Write-Host "開始打包 NuGet，版本: $Version" -ForegroundColor Green
dotnet pack SeanOne.Alchemy.csproj -c $Configuration -o $OutputDir -p:Version=$Version
