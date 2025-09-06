[xml]$csproj = Get-Content -Path StravaSDK/StravaSDK.csproj

$version = [version]$csproj.Project.PropertyGroup.PackageVersion
$newVersion = "{0}.{1}.{2}" -f $version.Major, $version.Minor, ($version.Build + 1)

$csproj.Project.PropertyGroup.PackageVersion = $newVersion

$csproj.Save("StravaSDK/StravaSDK.csproj")

Write-Host "Version bumped to $newVersion"

if ($env:GITHUB_OUTPUT) {
    echo "version=$newVersion" >> $env:GITHUB_OUTPUT
}
