@echo off
chcp 65001 >nul
title BitKovacs Indito
cd /d "%~dp0"

echo ========================================================
echo   BitKovacs - Backend API es React Frontend inditasa
echo ========================================================
echo.

echo [1/3] Backend API inditasa kulon ablakban (https://localhost:7023)...
start "BitKovacs API" /d "%~dp0BitKovacsAPI\BitKovacsAPI" cmd /k dotnet run --launch-profile https

echo [2/3] Varakozas az API elindulasara (max. 25 masodperc)...
powershell -NoProfile -Command "for ($i = 0; $i -lt 25; $i++) { try { $c = New-Object System.Net.Sockets.TcpClient('localhost', 7023); $c.Close(); Write-Host '      Az API elindult a 7023-as porton!'; exit 0 } catch { Start-Sleep -Seconds 1 } }; Write-Host '      Tovabblepes (ha az API meg fordul, ellenorizd a BitKovacs API ablakot)...'"

if not exist "%~dp0bitkovacs-frontend\node_modules" (
    echo       Hianyzo node_modules mappa - csomagok telepitese ^(npm install^)...
    pushd "%~dp0bitkovacs-frontend"
    call npm install
    popd
)

echo [3/3] React Frontend inditasa es megnyitasa a bongeszoben...
start "BitKovacs Frontend" /d "%~dp0bitkovacs-frontend" cmd /k npm run dev -- --open

echo.
echo Kesz! Az API es a React kulon ablakokban fut, a weboldal megnyilik a bongeszoben.
timeout /t 3 >nul
