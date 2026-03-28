Write-Host "Publishing QCmd..."
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true -o ./QCmd-publish
Write-Host "Copying QCmd.exe to Dropbox folder..."
Copy-Item -Path .\QCmd-publish\QCmd.exe -Destination D:\Dropbox\InWindowsPath\QCmd.exe -Force
Write-Host "Cleaning up..."
Remove-Item -Recurse -Force .\QCmd-publish
Write-Host "Done."

## cmd to set permanent path in windows
# setx PATH "%PATH%;D:\Dropbox\InWindowsPath"