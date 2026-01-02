@ECHO OFF
SETLOCAL

SET profileArg="-ProfileName IntegrationProjects"
SET configArg="-ConfigurationJsonFile '%~dp0TDevOps.Config.json'"
SET tasksArg="-Tasks Clean, Restore, Build, Pack, Push"
set buildArgs=%tasksArg% %profileArg% %configArg% %*

call Build.cmd %buildArgs%

ENDLOCAL
pause