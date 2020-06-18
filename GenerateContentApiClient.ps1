Remove-Item .\Insights.Content.Api.Client\ -Recurse -Force
openapi-generator generate -i .\content-api.yml -o .\Insights.Content.Api.Client -g csharp-netcore --package-name Insights.Content.Api.Client