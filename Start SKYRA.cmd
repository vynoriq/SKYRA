@echo off
rem Opens SKYRA. If it is already open, this brings its cockpit back.
cd /d "%~dp0"
if not exist "dist\v2\SkyraSpatial.exe" (echo SKYRA is not built yet. Run setup.ps1 first. & pause & exit /b 1)
tasklist /fi "imagename eq Skyra.exe" | find /i "Skyra.exe" >nul && "dist\app\skyra-cli.exe" quit >nul
start "" "dist\v2\SkyraSpatial.exe"
