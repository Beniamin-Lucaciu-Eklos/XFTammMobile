@ECHO OFF
SETLOCAL

SET profileArg="-ProfileName CrossPlatformOnlyProjects"
SET configArg="-ConfigurationJsonFile '%~dp0TDevOps.Config.json'"
SET tasksArg="-Tasks Clean, SwitchReferences, Restore"
set buildArgs=%tasksArg% %profileArg% %configArg% %*

call Build.cmd %buildArgs%

ENDLOCAL
pause