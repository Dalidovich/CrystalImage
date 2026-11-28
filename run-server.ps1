Set-Location -LiteralPath $PSScriptRoot
dotnet run --project src\CrystalImage.Server -c Release -- @args
