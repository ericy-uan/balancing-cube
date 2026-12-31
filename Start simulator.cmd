@echo off
setlocal
pushd "%~dp0"
set "runtime=%LOCALAPPDATA%\Cube150\env\Scripts\python.exe"
if not exist "%runtime%" (
  echo Preparing local simulator environment. Python 3.12 is recommended.
  python -m venv "%LOCALAPPDATA%\Cube150\env"
  if errorlevel 1 goto fail
)
"%runtime%" -c "import mujoco, numpy, sys; sys.exit(mujoco.__version__ != '4.2.0' or numpy.__version__.split('.')[0] != '2')" >nul 2>&1
if errorlevel 1 (
  echo Installing the simulation dependencies from PyPI.
  "%runtime%" -m pip install -r sim\requirements.txt
  if errorlevel 1 goto fail
)
"%runtime%" sim\serve.py %*
if errorlevel 1 goto fail
popd
exit /b 0
:fail
echo Simulator could not start. Check Python availability and the error above.
popd
pause
exit /b 1
