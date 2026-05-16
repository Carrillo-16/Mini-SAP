@echo off
cd /d C:\Users\default.DESKTOP-CNVIP6E\Desktop\Proyectos\Mini-SAP
echo Levantando Mini-SAP ERP UMG en http://localhost:5107
echo Mantenga esta ventana abierta mientras usa el sistema.
echo.
"C:\Program Files\dotnet\dotnet.exe" run --no-build --no-launch-profile --urls http://0.0.0.0:5107
echo.
echo El servidor se detuvo. Revise el mensaje anterior.
pause
