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
for /f %%i in ('powershell -NoProfile -Command "[guid]::NewGuid().ToString('N') + [guid]::NewGuid().ToString('N')" ') do set JWTKEY=%%i
dotnet user-secrets set "Jwt:Key" "%JWTKEY%"
