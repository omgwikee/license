@echo off
chcp 65001 >nul
title Запуск стенда

if not exist "%~dp0backend\bin" (
    echo Сначала запустите setup.bat (один раз)!
    pause
    exit /b 1
)

if not exist "%~dp0frontend\.env" (
    echo Сначала запустите setup.bat (один раз)!
    pause
    exit /b 1
)

echo Запускаю API (:5000) и клиент (:5173)...

start "API :5000 - НЕ ЗАКРЫВАТЬ" cmd /k "chcp 65001 >nul && cd /d %~dp0backend && dotnet run"

timeout /t 3 >nul

start "Vue :5173 - НЕ ЗАКРЫВАТЬ" cmd /k "chcp 65001 >nul && cd /d %~dp0frontend && npm run dev"

timeout /t 8 >nul
start http://localhost:5173

echo.
echo Стенд запущен: клиент http://localhost:5173, API http://localhost:5000/swagger
echo Учебные логины: teacher1 / admin1 / manager1 — пароль Passw0rd!
echo Чтобы остановить — закройте оба чёрных окна (или Ctrl+C в каждом).
timeout /t 10 >nul
