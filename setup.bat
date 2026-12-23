@echo off
chcp 65001 >nul
title Настройка проекта (один раз)

echo === Настройка проекта ЛР12-13 (запускается ОДИН раз) ===
echo.

set /p PGPW=Введите пароль PostgreSQL (user postgres): 

echo.
echo [1/4] Секреты (строка подключения и ключ JWT) — сохраняются локально, не в Git...
cd /d "%~dp0backend"
dotnet user-secrets init >nul
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_license_requests;Username=postgres;Password=%PGPW%"
dotnet user-secrets set "Jwt:Key" "local-dev-jwt-key-2026-0123456789abcdef-0123456789"

echo.
echo [2/4] Пакеты клиента...
cd /d "%~dp0frontend"
if not exist node_modules (
    npm install
)

echo.
echo [3/4] Файл окружения frontend\.env...
if not exist .env (
    (
        echo VITE_USE_MOCK=false
        echo VITE_API_BASE_URL=http://localhost:5000
    ) > .env
)
echo .env готов (mock выключен).

echo.
echo [4/4] Миграции БД и учебные данные...
cd /d "%~dp0backend"
dotnet tool install --global dotnet-ef >nul 2>&1
dotnet ef database update
psql -d course_license_requests -f ../db/seed.sql

echo.
echo === Готово! Теперь просто запускайте start.bat ===
pause
