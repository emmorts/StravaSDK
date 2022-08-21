$xml = [Xml](Get-Content .\StravaSDK\StravaSDK.csproj)
$version = $xml.Project.PropertyGroup.PackageVersion;

dotnet nuget push --source gitea .\StravaSDK\nupkgs\StravaSDK.$version.nupkg