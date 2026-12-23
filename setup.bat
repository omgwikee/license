@echo off
chcp 65001 >nul
title Nastroika proekta (odin raz)

echo === Nastroika proekta (zapuskaetsya ODIN raz) ===
echo.

set /p PGPW=Vvedite parol PostgreSQL (user postgres): 

echo.
echo [1/4] Sekrety (stroka podkluchenia i klyuch JWT) - lokalno, ne v Git...
cd /d "%~dp0backend"
dotnet user-secrets init >nul
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_license_requests;Username=postgres;Password=%PGPW%"
dotnet user-secrets set "Jwt:Key" "local-dev-jwt-key-2026-0123456789abcdef-0123456789"

echo.
echo [2/4] Pakety klienfa...
cd /d "%~dp0frontend"
if not exist node_modules (
    npm install
)

echo.
echo [3/4] File frontend\.env...
if not exist .env (
    echo VITE_USE_MOCK=false> .env
    echo VITE_API_BASE_URL=http://localhost:5000>> .env
)
echo .env gotov (mock vyklyuchen).

echo.
echo [4/4] Migracii BD i uchebnye dannye...
cd /d "%~dp0backend"
dotnet tool install --global dotnet-ef >nul 2>&1
dotnet ef database update
psql -d course_license_requests -f ../db/seed.sql

echo.
echo === Gotovo! Teper zapuskayte start.bat ===
pause
