$packageName = 'Informa.Insights.SearchApi.Client'
$output = ".\codegen\$packageName"
if (Test-Path $output) {
    Remove-Item $output -Recurse -Force
}
$version = Get-Content .\version.txt
openapi-generator generate `
    -o $output `
    -i .\content-api.yml `
    --package-name $packageName `
    -g csharp-netcore `
    -p targetFramework=netstandard2.0 `
    -p netCoreProjectFile=true `
    -p packageVersion=$version
