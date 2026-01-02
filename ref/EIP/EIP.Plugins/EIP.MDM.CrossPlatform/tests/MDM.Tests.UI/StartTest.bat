echo off
echo Build Web started

start /W NpmBuild.bat

if errorlevel 1 (
   echo Failure NpmStart
   GOTO error
)


echo Test complete Started
call StartTest_Internal_Configuration.bat
IF ERRORLEVEL 1 GOTO error

call StartTest-Configuration.bat
IF ERRORLEVEL 1 GOTO error




:error
set status=0
ECHO errors
GOTO End

:Success
set status=0
ECHO No errors
GOTO End




:End

pause
