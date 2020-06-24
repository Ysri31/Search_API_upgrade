$packageName = 'Informa.Insights.SearchApi'
$output = ".\codegen\$packageName"
if (Test-Path $output) {
    Remove-Item $output -Recurse -Force
}
$version = Get-Content .\version.txt
openapi-generator generate `
    -o $output `
    -i .\content-api.yml `
    -g aspnetcore `
    --package-name $packageName `
    -p swashbuckleVersion=5.0.0 `
    -p isLibrary=false `
    -p targetFramework=netcoreapp3.1 `
    -p aspnetCoreVersion=3.1 `
    -p packageVersion=$version

# This will replace all the code for the API Server in the real solution
# Probably better to just do a diff in the future
# Copy-Item "$output\src\$packageName" ".\src" -Recurse -Force

# Copy any new models into the models project
# They should also be removed from the API project, if that was copied
#Copy-Item "$output\src\$packageName\Models\*.*" ".\src\$packageName.Models" -Recurse -Force
#Copy-Item "$output\src\$packageName\Converters" ".\src\$packageName.Models" -Recurse -Force