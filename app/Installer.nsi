Unicode true
Name "Prayer Lock"
OutFile "../release/PrayerLock-Setup.exe"
RequestExecutionLevel user
InstallDir "$LOCALAPPDATA\Programs\PrayerLock"
Icon "PrayerLock.ico"
UninstallIcon "PrayerLock.ico"
SetCompressor /SOLID lzma
!include "MUI2.nsh"
!define MUI_FINISHPAGE_RUN_NOTCHECKED
!define MUI_FINISHPAGE_RUN "$INSTDIR\PrayerLock.exe"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"
!define ARP "Software\Microsoft\Windows\CurrentVersion\Uninstall\PrayerLock"
Section
 SetOutPath "$INSTDIR"
 File "../release/PrayerLock.exe"
 File "../README.txt"
 WriteUninstaller "$INSTDIR\Uninstall.exe"
 CreateShortcut "$SMPROGRAMS\Prayer Lock.lnk" "$INSTDIR\PrayerLock.exe"
 WriteRegStr HKCU "${ARP}" "DisplayName" "Prayer Lock"
 WriteRegStr HKCU "${ARP}" "DisplayVersion" "2.1.0"
 WriteRegStr HKCU "${ARP}" "DisplayIcon" "$INSTDIR\PrayerLock.exe"
 WriteRegStr HKCU "${ARP}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section "Uninstall"
 Delete "$INSTDIR\PrayerLock.exe"
 IfFileExists "$INSTDIR\PrayerLock.exe" 0 +3
 MessageBox MB_OK "Exit Prayer Lock from the tray, then uninstall again."
 Abort
 DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "PrayerLock"
 DeleteRegKey HKCU "${ARP}"
 Delete "$SMPROGRAMS\Prayer Lock.lnk"
 Delete "$INSTDIR\README.txt"
 Delete "$INSTDIR\Uninstall.exe"
 RMDir "$INSTDIR"
SectionEnd
