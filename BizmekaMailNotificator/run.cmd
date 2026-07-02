@echo off
setlocal

set BASEDIR=%~dp0

if not exist "%BASEDIR%log" mkdir "%BASEDIR%log"

if not exist "%BASEDIR%BizmekaMailNotificator.exe" (
    echo EXE not found
    exit /b 1
)

"%BASEDIR%BizmekaMailNotificator.exe" --config "%BASEDIR%config.yml" --log "%BASEDIR%log"

endlocal