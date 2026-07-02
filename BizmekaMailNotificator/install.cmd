@echo off
setlocal

set SERVICE_NAME=BizmekaMailNotificator
set DISPLAY_NAME=Bizmeka Mail Notificator
set BASEDIR=%~dp0

if not exist "%BASEDIR%BizmekaMailNotificator.exe" (
    echo EXE not found: "%BASEDIR%BizmekaMailNotificator.exe"
    exit /b 1
)

if not exist "%BASEDIR%config.yml" (
    echo config.yml not found: "%BASEDIR%config.yml"
    exit /b 1
)

if not exist "%BASEDIR%log" mkdir "%BASEDIR%log"

sc create "%SERVICE_NAME%" ^
 binPath= "\"%BASEDIR%BizmekaMailNotificator.exe\" --config \"%BASEDIR%config.yml\" --log \"%BASEDIR%log\"" ^
 DisplayName= "%DISPLAY_NAME%" ^
 start= auto

sc description "%SERVICE_NAME%" "Bizmeka Mail Notificator Service"

echo.
echo ===============================================================
echo Service has been created successfully.
echo.
echo Before starting the service, configure the Log On account:
echo.
echo 1. Open Services (services.msc)
echo 2. Open the properties of "%DISPLAY_NAME%"
echo 3. Select the "Log On" tab
echo 4. Choose "This account"
echo 5. Enter your current Windows account and password
echo 6. Apply the changes and then start the service
echo ===============================================================
echo.

endlocal