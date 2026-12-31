**English** · [Português (Brasil)](README.pt-BR.md)

# BubblesScreenSaver — Bubbles for Windows

**Bubble** launches the original Windows Bubbles screen saver over your desktop after **5 minutes without mouse or keyboard input**. Move the mouse or press a key to dismiss the bubbles. Bubble keeps running in the background for the next idle period.

Task Scheduler starts Bubble at sign-in. Bubble uses [GetLastInputInfo](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getlastinputinfo) to measure the time since the last input in your session. CPU and disk activity do not reset the timer, so the bubbles may also appear during videos and presentations.

> [!IMPORTANT]
> Your desktop stays visible. Bubble does not lock your session. Press **Win + L** to lock your computer when you step away.

## Install

You need Windows 10 or 11 with .NET Framework 4.x and the Windows screen saver at `%WINDIR%\System32\Bubbles.scr`. The project includes a compiled copy of Bubble.

1. On GitHub, select **Code → Download ZIP**. Extract the project to a permanent folder such as `C:\Scripts\ScreenSaver`.
2. Keep [Bubble.exe](exe/Bubble.exe) and [Tempo.txt](exe/Tempo.txt) together in `C:\Scripts\ScreenSaver\exe`.
3. If you rely on the Windows screen saver to lock your session, keep that protection enabled. Otherwise, press **Win + R**, run `control desk.cpl,,@screensaver`, select **(None)** and click **Apply**. This prevents Windows from launching a second screen saver with a black background.
4. In Windows power settings, set both the display timeout and sleep timer to intervals longer than the Bubble timeout.

## Run and test

Double-click `exe\Bubble.exe`. Bubble runs without a window. To verify that it started, open **Task Manager → Details** and look for **Bubble.exe**.

For a quick test, enter only `10` in `exe\Tempo.txt`, save the file and leave the mouse and keyboard untouched for about 10 seconds. Bubbles should appear over the desktop. Move the mouse to dismiss them, then save `300` to restore the five-minute timeout.

## Start automatically at sign-in

If you started Bubble manually, end **Bubble.exe** in Task Manager before running the scheduled task. Bubble allows one instance per session.

1. Press **Win + R**, enter `taskschd.msc` and press **Enter**.
2. Select **Task Scheduler Library → Import Task…** and open the exported task XML. If you have no XML file, select **Create Task…** and name it `Bubbles Screensaver`. For an existing task, open **Properties**.
3. Review the settings below. An imported task may still refer to the original computer's account and paths.

| Tab | Settings |
| --- | --- |
| General | Choose your account and **Run only when user is logged on**. Leave **Run with highest privileges** unchecked. |
| Triggers | Enable **At log on** for your account. |
| Actions | Use a single **Start a program** action pointing to `C:\Scripts\ScreenSaver\exe\Bubble.exe` with no arguments. Adjust the path and the optional **Start in** folder to match your installation. |
| Conditions | Clear the idle condition. To run on battery power, clear the AC power restrictions as well. |
| Settings | Allow the task to run on demand, clear the execution time limit and select **Do not start a new instance**. |

Click **OK**. To start immediately, right-click the task and select **Run**. **Running** means the monitor is active. **Ready** means the task is waiting for its next trigger.

## Customize the timeout

Save a single whole number from **1 to 86400** in [exe/Tempo.txt](exe/Tempo.txt). The value is in seconds. Bubble checks the file every two seconds while monitoring, so you can change the timeout without restarting Bubble or editing the task.

| Timeout | Tempo.txt |
| --- | ---: |
| 10 seconds | `10` |
| 1 minute | `60` |
| **5 minutes (project default)** | **`300`** |
| 15 minutes | `900` |
| 30 minutes | `1800` |

If the file is missing or invalid, Bubble keeps the last valid value. Until it reads a valid value for the first time after startup, it uses 60 seconds.

## Troubleshooting

- **No bubbles appear.** Press **Win + R** and run `%WINDIR%\System32\Bubbles.scr /s`. If that works, check the task's account and executable path, then look for `Bubble.exe` in Task Manager.
- **The background is black.** Check whether the Windows screen saver is also starting and confirm that the task runs `Bubble.exe` in your signed-in session.
- **The timeout stays the same.** Check that the file is named `Tempo.txt` with no duplicate extension and sits beside the running executable.

## Uninstall

End and delete the scheduled task. If you started Bubble manually, end `Bubble.exe` in Task Manager. Delete the project folder and restore your preferred screen saver and power settings.

## Build and contribute

The source is in [src/Bubble.cs](src/Bubble.cs). Stop Bubble before rebuilding. On 64-bit Windows with the .NET Framework compiler installed, run this command in PowerShell from the project root.

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /optimize+ /out:exe\Bubble.exe src\Bubble.cs
```

To report a problem, open an issue with your Windows version, timeout, startup method and steps to reproduce. Remove personal identifiers such as computer names, usernames and security identifiers (SIDs) before sharing exported XML files.

To propose a change, create a branch in your fork and open a pull request describing the change and your tests. Check two activation cycles, change the timeout while Bubble is running and verify startup after signing in.
