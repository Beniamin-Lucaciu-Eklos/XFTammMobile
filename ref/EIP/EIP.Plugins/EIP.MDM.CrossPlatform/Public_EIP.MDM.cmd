@ECHO OFF
SETLOCAL

SET profileArg="-ProfileName DefaultProjects"
SET configArg="-ConfigurationJsonFile '%~dp0TDevOps.Config.json'"
SET tasksArg="-Tasks Clean"
set buildArgs=%tasksArg% %profileArg% %configArg%

call Build.cmd %buildArgs%



nuget restore Terranova.EIP.Plugin.MDM.CrossPlatform.sln 

msbuild src\MDM\MDM.csproj /p:DeployOnBuild=true /p:PublishProfile=Properties\PublishProfiles\Default.pubxml /p:Configuration=Release


ENDLOCAL

pause 


echo "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\msbuild" src\MDM\MDM.csproj /p:DeployOnBuild=true /p:PublishProfile=Properties\PublishProfiles\Default.pubxml /p:Configuration=Release



