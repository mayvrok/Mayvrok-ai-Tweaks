@echo off
echo Building AntiGravity WinTweak...
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:Mayvrok-ai-Tweaks.exe AntiGravityApp\Program.cs AntiGravityApp\MainForm.cs
echo.
echo Build complete! You can run Mayvrok-ai-Tweaks.exe
pause
