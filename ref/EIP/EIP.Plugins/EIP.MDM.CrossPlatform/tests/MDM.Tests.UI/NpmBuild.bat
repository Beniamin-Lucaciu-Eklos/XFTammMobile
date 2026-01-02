cd "C:\Dev\RetiMDMNew"

rmdir /s /Q dist

call npm run build-standalone

xcopy  /s /y C:\Dev\RetiMDMNew\TestComplete\FirstInstallation C:\Dev\RetiMDMNew\dist\app

echo 'Pubblicazione Completata'
exit ERRORLEVEL