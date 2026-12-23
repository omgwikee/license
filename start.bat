@echo off
chcp 65001 >nul
title Zapusk stenda

if not exist "%~dp0backend\bin" (
    echo Snachala zapustite setup.bat (odin raz)!
    pause
    exit /b 1
)

if not exist "%~dp0frontend\.env" (
    echo Snachala zapustite setup.bat (odin raz)!
    pause
    exit /b 1
)

echo Zapusk API (:5000) i klienfa (:5173)...

start "API :5000 - NE ZAKRYVAT" cmd /k "cd /d %~dp0backend && dotnet run"

timeout /t 3 >nul

start "Vue :5173 - NE ZAKRYVAT" cmd /k "cd /d %~dp0frontend && npm run dev"

timeout /t 8 >nul
start http://localhost:5173

echo.
echo Stend zapuschen: http://localhost:5173 i http://localhost:5000/swagger
echo Loginy: teacher1 / admin1 / manager1 - parol Passw0rd!
echo Ostanovka - zakroyte oba chyornyh okna.
timeout /t 10 >nul
