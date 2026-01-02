
echo off

rem echo "exit /B 0"

set prjName=MainTests
set nameTest=%~1

set datetimef=%date:~-4%%date:~3,2%%date:~0,2%%time:~0,2%%time:~3,2%%time:~6,2%
Set dirResult=Result/%nameTest%_%prjName%%datetimef%
rem ECHO %dirResult%
mkdir "%dirResult%"

"C:\Program Files (x86)\SmartBear\TestComplete 14\x64\Bin\TestComplete.exe" "TwsWebtestUI.pjs" /item:"login|%nameTest%|CloseBrowser" /r /ns /p:%prjName% /ExportSummary:"%dirResult%\JUnit-report.xml" /ExportLog:"%dirResult%\index.htm" /pv:baseurl=localhost/mdm3 /exit


IF ERRORLEVEL 1001 GOTO NotEnoughDiskSpace
IF ERRORLEVEL 1000 GOTO AnotherInstance
IF ERRORLEVEL 127 GOTO DamagedInstall
IF ERRORLEVEL 4 GOTO Timeout
IF ERRORLEVEL 3 GOTO CannotRun
IF ERRORLEVEL 2 GOTO Errors
IF ERRORLEVEL 1 GOTO Warnings
IF ERRORLEVEL 0 GOTO Success
IF ERRORLEVEL -1 GOTO LicenseFailed



:NotEnoughDiskSpace
ECHO There is not enough free disk space to run TestComplete
GOTO End
 
:AnotherInstance
ECHO Another instance of TestComplete is already running
GOTO End
 
:DamagedInstall
ECHO TestComplete installation is damaged or some files are missing
GOTO End
 
:Timeout
ECHO Timeout elapses
GOTO End
 
:CannotRun
ECHO The script cannot be run
GOTO End
 
:Errors
ECHO There are errors
GOTO End
 
:Warnings

ECHO There are warnings
GOTO End
 
:Success

ECHO No errors
GOTO End
 
:LicenseFailed
ECHO License check failed
GOTO End
 
:End

exit /B %ERRORLEVEL%

