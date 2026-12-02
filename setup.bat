@echo off
echo ========================================
echo Gridlock Project Setup
echo ========================================
echo.
echo This script will set up the Gridlock Unity project.
echo It will:
echo   1. Create all scenes (MainMenu, LevelSelect, Game, LevelGenerator)
echo   2. Create all prefabs (BlockPrefab, LevelButtonPrefab, CellPrefab)
echo   3. Register scenes in EditorBuildSettings
echo.
echo Make sure Unity is NOT running before executing this script.
echo.
pause

echo.
echo Starting Unity setup...
echo.

REM Get Unity path from registry
for /f "tokens=2*" %%a in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\Unity Technologies\Installer" /v "Location" 2^>nul') do set UNITY_PATH=%%b

if not defined UNITY_PATH (
    echo Error: Unity not found in registry. Please specify the path manually.
    goto :manual
)

echo Found Unity at: %UNITY_PATH%\Unity.exe
echo.

:manual
set /p UNITY_PATH="Enter Unity installation path (e.g., C:\Program Files\Unity\Hub\Editor\2022.3.15f1\Editor\Unity): "

echo.
echo Running Unity in batch mode...
echo.

%UNITY_PATH% -projectPath "%~dp0" -executeMethod Gridlock.Tools.ProjectSetupTool.SetupEverything -quit -batchmode -logFile -

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo Setup completed successfully!
    echo ========================================
    echo.
    echo Next steps:
    echo   1. Open the project in Unity
    echo   2. Open Assets/Scenes/MainMenu.unity
    echo   3. Press Play
    echo   4. Enjoy!
    echo.
) else (
    echo.
    echo ========================================
    echo Setup encountered errors.
    echo ========================================
    echo.
    echo Please open the project in Unity and check the Console window.
    echo You can also run the setup manually from the menu:
    echo   Tools > Gridlock > Setup Project
    echo.
)

pause
