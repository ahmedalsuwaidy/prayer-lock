# Prayer Lock for Windows

Prayer Lock runs in the system tray and locks your Windows session after each Adhan. For example, if Dhuhr starts at 12:27 PM and you choose a ten-minute delay, the countdown starts at 12:27 and Windows locks at 12:37 PM.

[Download Prayer Lock](../../releases) | [Setup](#install-and-configure) | [Privacy](#location-and-privacy)

## Highlights

- Runs in the system tray and can lock Windows after each Adhan.
- Set a separate 0–60 minute delay for each prayer.
- Choose a city and country or use Windows location detection, and select a calculation method.
- Customize the countdown overlay and preview it before use.
- Unlock using Windows Hello, a PIN, or a password.

## نبذة بالعربية

يعمل Prayer Lock في علبة النظام ويقفل جلسة Windows بعد الأذان، مع إمكانية تحديد تأخير مستقل لكل صلاة. يمكن اختيار المدينة والدولة أو استخدام موقع Windows، وتخصيص عرض العد التنازلي.

[تنزيل Prayer Lock](../../releases) — يتطلب Windows 10 أو 11 و.NET Framework 4.8. راجع خطوات الإعداد والخصوصية أدناه.

## Frequently asked questions

**Can I use it offline?** Offline operation requires a cached schedule for the selected location, method, and date.

**How do I unlock Windows?** Use Windows Hello, your PIN, or your password.

**Are the binaries signed?** The 2.1 binaries are unsigned; Defender policies may block them. Keep Windows protections enabled.

## Install and configure

Use the installer or standalone EXE from [Releases](../../releases). Windows 10 or 11 with .NET Framework 4.8 is required. The 2.1 binaries are unsigned and Defender policies may block them. Keep Windows protections enabled.

1. Open **Location** and select Windows location detection or enter a city and country. Choose the calculation method used locally. The default is UAE method 16.
2. Leave automatic locking off, save and confirm the request to AlAdhan. Check the times against your mosque.
3. Set a delay of 0–60 minutes independently for Fajr, Dhuhr, Asr, Maghrib and Isha. Zero locks at Adhan. Each defaults to ten minutes.
4. Enable **Automatic Windows lock** and save. For automatic startup, enable **Start in the tray** under Location.
5. Close the window to keep running. Right-click the tray icon to exit.

## Countdown and Windows sign-in

**Scheduled locks happen without confirmation.** The overlay closes and the app calls LockWorkStation. Unlock through Windows Hello, PIN or password. The app records each attempt to prevent repeat locks for the same prayer. Keep the PC awake and signed in.

**Test countdown** previews the overlay for 15 seconds. Scheduled locks still apply. **Test Windows lock** asks before locking immediately.

## Gaming overlay

| Style | Appearance |
| --- | --- |
| 1 | Mosque, countdown and line |
| 2 (default) | White countdown and shrinking line |
| 3 | Line only |
| 4 | Circle and line |

The transparent, click-through overlay starts at the top right of the primary display. Adjust screen, placement, scale, font, line length, thickness, opacity, digits and sound with the live preview. Choose a fixed color or use green above 50%, yellow down to 20%, orange below 20% and red for the final 30 seconds. The app uses a desktop window without game injection. Exclusive fullscreen can hide it while the timer continues.

## Location and privacy

After confirmation, the app sends a city and country or coordinates rounded to three decimals to [AlAdhan](https://aladhan.com/prayer-times-api) over HTTPS. It refreshes daily and checks automatic location hourly. If detection fails it uses the last known location or fallback city. Monthly schedules, settings and lock history stay under %LOCALAPPDATA%\\PrayerLock after uninstall. Offline operation requires a cached schedule for the selected location, method and date.

## Development

Run Build.cmd from the repository root on Windows with the .NET Framework compiler and NSIS installed. Outputs go to release/. The optional PRAYERLOCK_CERT variable selects a signing certificate by thumbprint with SignTool on PATH.

See [testing instructions](Testing.txt) and the [Windows guide](README.txt). Version 2.1 passed 137 checks under Mono. Native lock, game focus, mixed DPI and installation still require Windows validation.
