@echo off
setlocal EnableExtensions

rem Example only: edit TOOL_DIR to the folder where the official scrcpy ZIP was extracted.
set "TOOL_DIR=%LOCALAPPDATA%\AndroidMirror\scrcpy"
set "ADB=%TOOL_DIR%\adb.exe"
set "SCRCPY=%TOOL_DIR%\scrcpy.exe"

rem Leave blank when only one authorized phone is connected.
rem For multiple phones, replace the value with the chosen device's serial from: adb devices -l
rem Keep the real serial local; do not commit it or paste it into public reports.
set "DEVICE_SERIAL="

if not exist "%ADB%" goto missing
if not exist "%SCRCPY%" goto missing

"%ADB%" devices -l
echo.
echo If more than one device is listed, edit DEVICE_SERIAL in this file first.
echo.

if defined DEVICE_SERIAL (
    "%SCRCPY%" -s "%DEVICE_SERIAL%" --no-audio
) else (
    "%SCRCPY%" --no-audio
)
if errorlevel 1 goto failed
exit /b 0

:missing
echo Could not find adb.exe or scrcpy.exe in:
echo "%TOOL_DIR%"
echo Download the official Windows scrcpy release and extract it to TOOL_DIR.
echo.
pause
exit /b 1

:failed
echo.
echo Could not start mirroring. Check USB debugging authorization and the selected device.
echo.
pause
exit /b 1

