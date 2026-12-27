PRAYER LOCK 2.1   |   Windows 10 (22H2) and Windows 11

Install with PrayerLock-Setup.exe or keep PrayerLock.exe in a permanent folder.
Use one copy. Exit the prototype first to avoid duplicate locks. No Python or
administrator rights required. Uses the Windows .NET Framework 4.8 desktop
runtime. These builds are unsigned. SmartScreen may show an unknown publisher.

FIRST RUN
Open Location. Enable Windows Location Services and desktop app access for
automatic coordinates. Set your fallback city, country and calculation method.
Click Save settings, confirm the AlAdhan request and verify Schedule against your mosque. Each row shows
the next occurrence in the prayer location's time zone, including the weekday.
Method 16 (Dubai) is the initial UAE default. Method 3 is Muslim World League,
4 Umm al-Qura, 2 ISNA. Standard Asr. The method stays fixed during travel.
AlAdhan calculates timings. This is not an official Awqaf timetable.
If you used the prototype, its saved city and method are imported in manual
mode. Select automatic detection under Location to switch.

Automatic Windows lock starts OFF. Set each delay (default 10 minutes), tick
Automatic Windows lock and save. At 0 minutes Windows locks at Adhan with
no countdown. Sunrise is excluded. The app never collects credentials.
Windows handles sign-in. Use a protected account with a PIN, Hello or password.
Test Windows lock asks for confirmation and really locks your session.
Overlay > Test countdown runs for 15 seconds without calling the lock API.
Scheduled locks still apply during tests and take priority over previews.
The preview fits oversized designs to its panel. Options 3 and 4 hide digits.
Adaptive colors override the fixed color. Sound is off initially.

Close or minimize to keep running. Double-click the tray icon to reopen,
or right-click for refresh and exit. Startup is off by default.
Enable it in Location and save. Keep your clock correct and PC awake.
The app resumes an active delay, skips deadlines missed by a minute or more,
and records each lock attempt by prayer date and name before calling Windows.
A failed attempt is not retried. Overlapping delays show the earliest deadline.
Keep the app running for background updates. Check the displayed location
after travel. Automatic detection checks hourly and on daily refresh.
If unavailable, the last detected coordinates or fallback city are used.
Refresh manually after changing Windows location permissions.

DATA AND NETWORK
AlAdhan receives the city/country or coordinates rounded to 3 decimals, plus
the calculation method over HTTPS. Windows supplies coordinates if available.
Current and adjacent months are cached by location and method. No future
locks are possible beyond valid cached dates without internet. Settings,
coordinates, cache and lock history remain in %LOCALAPPDATA%\PrayerLock
after uninstall. Remove that folder manually only if you also want to delete
the prototype data. Exit from the tray before uninstalling or upgrading.

GAMES AND WINDOWS TESTS
A transparent topmost desktop window uses no game hooks or injection.
Use windowed or borderless fullscreen. Exclusive fullscreen, other topmost
windows, protected surfaces, secure desktops and anti-cheat policies may hide
it. A hidden overlay does not cancel a lock. No universal game guarantee.
On a Windows PC verify installation, startup after sign-in, tray exit,
location permission and travel, offline restart, mixed DPI displays, sound,
game focus and click-through, resource usage, and a real scheduled lock
followed by manual sign-in without another lock. Check uninstall as well.
