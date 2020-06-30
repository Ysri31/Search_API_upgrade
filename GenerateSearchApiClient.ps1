# validate first
$result = (openapi-generator validate -i .\content-api.yml)
$anyErrors = $false
($result | ForEach-Object {If ($_.toLower().Contains("exception")) { $anyErrors = $true }})

if ($anyErrors) {
    Write-Host "Validation Failed" -ForegroundColor Red
    $result
}
else {
    Write-Host "Validation Passed" -ForegroundColor Green
    $packageName = 'Informa.Insights.SearchApi.Client'
    $output = ".\codegen\$packageName"
    if (Test-Path $output) {
        Write-Host "Removing $output" -ForegroundColor Yellow
        Get-ChildItem -Path $output -Recurse | Remove-Item -Force -Recurse 
    }
    $version = Get-Content .\version.txt
    Write-Host "Generating Client v$version in $output" -ForegroundColor Green
    openapi-generator generate `
        -o $output `
        -i .\content-api.yml `
        --package-name $packageName `
        -g csharp-netcore `
        -p targetFramework=netstandard2.0 `
        -p netCoreProjectFile=true `
        -p packageVersion=$version
}