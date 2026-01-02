@ECHO OFF
SETLOCAL

SET profileArg="-ProfileName DefaultPackages"
SET configArg="-ConfigurationJsonFile '%~dp0TDevOps.Config.json'"
SET tasksArg="-Tasks Publish"
SET publishArgs="-PublishFolder '%CD%\MDM.precompiled' -Deploy 1 -DeployFolder 'C:\Deploy\MDM_3.0\EIP.MDM' -DeployZipTag local" 
set buildArgs=%tasksArg% %profileArg% %configArg% 

call Build.cmd %buildArgs%

ENDLOCAL
pause