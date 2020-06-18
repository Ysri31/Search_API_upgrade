Remove-Item .\content-api-client\ -Recurse -Force
openapi-generator generate -i .\content-api.yml -o .\content-api-client -g csharp-netcore --package-name ContentApi