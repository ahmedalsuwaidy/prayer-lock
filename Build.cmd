@echo off
setlocal
set "FX=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%FX%\csc.exe" set "FX=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
if not exist release mkdir release
"%FX%\csc.exe" /nologo /target:winexe /optimize+ /win32icon:app\PrayerLock.ico /out:release\PrayerLock.exe /reference:System.Device.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Runtime.Serialization.dll app\*.cs
if errorlevel 1 exit /b 1
if defined PRAYERLOCK_CERT (
 signtool sign /sha1 "%PRAYERLOCK_CERT%" /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 release\PrayerLock.exe
 if errorlevel 1 exit /b 1
 signtool verify /pa release\PrayerLock.exe
 if errorlevel 1 exit /b 1
)
"%ProgramFiles(x86)%\NSIS\makensis.exe" app\Installer.nsi
if errorlevel 1 exit /b 1
if defined PRAYERLOCK_CERT (
 signtool sign /sha1 "%PRAYERLOCK_CERT%" /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 release\PrayerLock-Setup.exe
 if errorlevel 1 exit /b 1
 signtool verify /pa release\PrayerLock-Setup.exe
 if errorlevel 1 exit /b 1
)
