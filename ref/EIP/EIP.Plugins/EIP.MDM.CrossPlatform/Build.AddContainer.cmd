@ECHO OFF
SETLOCAL

SET profileArg="-ProfileName TestComplete"
SET configArg="-ConfigurationJsonFile '%~dp0TDevOps.Config.json'"
SET tasksArg="-Tasks Add-Containers"
set buildArgs=%tasksArg% %profileArg% %configArg% %*

call Build.cmd %buildArgs%

ENDLOCAL
pause