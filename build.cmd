@echo off
rem === Build SliceCraft.OptimizationMod ===
rem If MiSide is not at D:\SteamLibrary\steamapps\common\MiSide,
rem pass the game folder as the first argument:
rem   build.cmd "C:\Program Files (x86)\Steam\steamapps\common\MiSide"

setlocal
set SDK=%~dp0..\tools\sdk\dotnet.exe
if not exist "%SDK%" (
    set SDK=dotnet.exe
)

set GAMEDIR=%~1
if "%GAMEDIR%"=="" (
    dotnet build -c Release "%~dp0OptimizationMod.csproj" -p:MiSideDir="D:\SteamLibrary\steamapps\common\MiSide"
) else (
    dotnet build -c Release "%~dp0OptimizationMod.csproj" -p:MiSideDir="%GAMEDIR%"
)

echo.
echo Output: %~dp0bin\Release\SliceCraft.OptimizationMod.dll
