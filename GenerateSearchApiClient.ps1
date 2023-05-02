# validate first
$openApiYaml = '.\content-api.yml'
$result = (openapi-generator-cli validate -i $openApiYaml)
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
    #$version = Get-Content .\version.txt
    $version = '0.0.1'
    foreach($line in Get-Content $openApiYaml ) {
        if($line.TrimStart().StartsWith('version:')) {
            $version = $line.TrimStart().Substring('version:'.Length).Trim()
            break
        }
    }

    Write-Host "Generating Client v$version in $output" -ForegroundColor Green
    openapi-generator-cli generate `
        -o $output `
        -i $openApiYaml `
        --package-name $packageName `
        -g csharp-netcore `
        -p targetFramework=netstandard2.0 `
        -p netCoreProjectFile=true `
        -p packageVersion=$version
}