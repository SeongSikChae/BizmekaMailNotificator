@echo off
setlocal

set SERVICE_NAME=BizmekaMailNotificator

sc stop "%SERVICE_NAME%"
sc delete "%SERVICE_NAME%"

endlocal