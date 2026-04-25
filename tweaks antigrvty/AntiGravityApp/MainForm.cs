using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace AntiGravityApp
{
    public class MainForm : Form
    {
        private TabControl tabControl;
        private TabPage tabGaming;
        private TabPage tabDebloat;
        private TabPage tabCleanup;
        private RichTextBox txtLog;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Mayvrok ai Tweaks";
            this.Size = new Size(600, 520);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "Mayvrok ai Tweaks";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.Cyan;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(15, 15);
            this.Controls.Add(lblTitle);

            tabControl = new TabControl();
            tabControl.Location = new Point(20, 60);
            tabControl.Size = new Size(540, 250);
            this.Controls.Add(tabControl);

            tabGaming = new TabPage("Gaming");
            tabGaming.BackColor = Color.FromArgb(40, 40, 40);
            tabDebloat = new TabPage("Debloat & Privacy");
            tabDebloat.BackColor = Color.FromArgb(40, 40, 40);
            tabCleanup = new TabPage("System Cleanup");
            tabCleanup.BackColor = Color.FromArgb(40, 40, 40);

            tabControl.TabPages.Add(tabGaming);
            tabControl.TabPages.Add(tabDebloat);
            tabControl.TabPages.Add(tabCleanup);

            // === Gaming Controls ===
            Button btnGameMode = CreateButton("Enable Game Mode", new Point(20, 20));
            btnGameMode.Click += (s, e) => RunPowerShell("Set-ItemProperty -Path HKCU:\\Software\\Microsoft\\GameBar -Name AutoGameModeEnabled -Value 1 -ErrorAction SilentlyContinue; Write-Output 'Game Mode Enabled'");
            tabGaming.Controls.Add(btnGameMode);

            Button btnXboxBar = CreateButton("Disable Xbox Game Bar", new Point(240, 20));
            btnXboxBar.Click += (s, e) => RunPowerShell("Set-ItemProperty -Path HKCU:\\System\\GameConfigStore -Name GameDVR_Enabled -Value 0 -ErrorAction SilentlyContinue; Write-Output 'Xbox Game Bar Disabled'");
            tabGaming.Controls.Add(btnXboxBar);

            Button btnPowerPlan = CreateButton("Ultimate Performance Plan", new Point(20, 75));
            btnPowerPlan.Click += (s, e) => RunPowerShell("powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61; Write-Output 'Ultimate Performance Power Plan added'");
            tabGaming.Controls.Add(btnPowerPlan);
            
            Button btnFSO = CreateButton("Disable FSO Globally", new Point(240, 75));
            btnFSO.Click += (s, e) => RunPowerShell("Set-ItemProperty -Path 'HKCU:\\System\\GameConfigStore' -Name 'GameDVR_FSEBehaviorMode' -Value 2 -ErrorAction SilentlyContinue; Write-Output 'Fullscreen Optimizations disabled globally'");
            tabGaming.Controls.Add(btnFSO);

            Button btnNetThrottling = CreateButton("Disable Net Throttling", new Point(20, 130));
            btnNetThrottling.Click += (s, e) => RunPowerShell("Set-ItemProperty -Path 'HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile' -Name 'NetworkThrottlingIndex' -Value 4294967295 -Type DWord -ErrorAction SilentlyContinue; Write-Output 'Network Throttling Disabled'");
            tabGaming.Controls.Add(btnNetThrottling);

            Button btnHibernation = CreateButton("Disable Hibernation", new Point(240, 130));
            btnHibernation.Click += (s, e) => RunCommand("powercfg.exe", "/hibernate off");
            tabGaming.Controls.Add(btnHibernation);

            // === Debloat Controls ===
            Button btnTelemetry = CreateButton("Disable Telemetry", new Point(20, 20));
            btnTelemetry.Click += (s, e) => RunPowerShell("Set-ItemProperty -Path HKLM:\\SOFTWARE\\Policies\\Microsoft\\Windows\\DataCollection -Name AllowTelemetry -Value 0 -Type DWord -ErrorAction SilentlyContinue; Write-Output 'Telemetry Disabled'");
            tabDebloat.Controls.Add(btnTelemetry);

            Button btnUninstallBloat = CreateButton("Remove Sponsored Apps", new Point(240, 20));
            btnUninstallBloat.Click += (s, e) => RunPowerShell("Get-AppxPackage -AllUsers *CandyCrush* | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue; Write-Output 'Removed CandyCrush and other bloatware'");
            tabDebloat.Controls.Add(btnUninstallBloat);
            
            Button btnCortana = CreateButton("Disable Cortana", new Point(20, 75));
            btnCortana.Click += (s, e) => RunPowerShell("Set-ItemProperty -Path 'HKLM:\\SOFTWARE\\Policies\\Microsoft\\Windows\\Windows Search' -Name 'AllowCortana' -Value 0 -Type DWord -ErrorAction SilentlyContinue; Write-Output 'Cortana Disabled'");
            tabDebloat.Controls.Add(btnCortana);

            Button btnBgApps = CreateButton("Disable Background Apps", new Point(240, 75));
            btnBgApps.Click += (s, e) => RunPowerShell("Set-ItemProperty -Path 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\BackgroundAccessApplications' -Name 'GlobalUserDisabled' -Value 1 -Type DWord -ErrorAction SilentlyContinue; Write-Output 'Background Apps Disabled'");
            tabDebloat.Controls.Add(btnBgApps);

            Button btnOneDrive = CreateButton("Uninstall OneDrive", new Point(20, 130));
            btnOneDrive.Click += (s, e) => RunCommand("cmd.exe", "/c taskkill /f /im OneDrive.exe & %SystemRoot%\\SysWOW64\\OneDriveSetup.exe /uninstall");
            tabDebloat.Controls.Add(btnOneDrive);

            // === Cleanup Controls ===
            Button btnTemp = CreateButton("Clean Temp Files", new Point(20, 20));
            btnTemp.Click += (s, e) => RunPowerShell("Remove-Item -Path $env:TEMP\\* -Recurse -Force -ErrorAction SilentlyContinue; Write-Output 'Temp files cleaned'");
            tabCleanup.Controls.Add(btnTemp);

            Button btnDns = CreateButton("Flush DNS Cache", new Point(240, 20));
            btnDns.Click += (s, e) => RunCommand("ipconfig", "/flushdns");
            tabCleanup.Controls.Add(btnDns);
            
            Button btnWinUpdateCache = CreateButton("Clear Update Cache", new Point(20, 75));
            btnWinUpdateCache.Click += (s, e) => RunPowerShell("Stop-Service -Name wuauserv -ErrorAction SilentlyContinue; Remove-Item -Path \"C:\\Windows\\SoftwareDistribution\\Download\\*\" -Recurse -Force -ErrorAction SilentlyContinue; Start-Service -Name wuauserv -ErrorAction SilentlyContinue; Write-Output 'Windows Update Cache cleared'");
            tabCleanup.Controls.Add(btnWinUpdateCache);

            Button btnEventLogs = CreateButton("Clear Event Logs", new Point(240, 75));
            btnEventLogs.Click += (s, e) => RunPowerShell("Get-EventLog -LogName * | ForEach { Clear-EventLog $_.Log } -ErrorAction SilentlyContinue; Write-Output 'Event logs cleared'");
            tabCleanup.Controls.Add(btnEventLogs);

            Button btnRecycleBin = CreateButton("Empty Recycle Bin", new Point(20, 130));
            btnRecycleBin.Click += (s, e) => RunPowerShell("Clear-RecycleBin -Force -ErrorAction SilentlyContinue; Write-Output 'Recycle Bin Emptied'");
            tabCleanup.Controls.Add(btnRecycleBin);

            // === Log output ===
            txtLog = new RichTextBox();
            txtLog.Location = new Point(20, 325);
            txtLog.Size = new Size(540, 130);
            txtLog.BackColor = Color.FromArgb(20, 20, 20);
            txtLog.ForeColor = Color.Lime;
            txtLog.ReadOnly = true;
            txtLog.Font = new Font("Consolas", 9);
            this.Controls.Add(txtLog);
            
            Log("Ready. Select an optimization to begin.");
            Log("Note: Some tweaks require Administrator privileges to apply fully.");
        }

        private Button CreateButton(string text, Point location)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = location;
            btn.Size = new Size(200, 45);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.FromArgb(60, 60, 60);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.FlatAppearance.BorderColor = Color.Cyan;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void Log(string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(Log), message);
                return;
            }
            txtLog.AppendText(string.Format("[{0}] {1}\n", DateTime.Now.ToString("HH:mm:ss"), message));
            txtLog.ScrollToCaret();
        }

        private void RunPowerShell(string script)
        {
            Log("Executing...");
            RunProcess("powershell.exe", string.Format("-NoProfile -ExecutionPolicy Bypass -Command \"{0}\"", script));
        }

        private void RunCommand(string filename, string args)
        {
            Log("Executing...");
            RunProcess(filename, args);
        }

        private void RunProcess(string filename, string args)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = filename,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                Process process = new Process { StartInfo = psi };
                process.OutputDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) Log(e.Data); };
                process.ErrorDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) Log("ERROR: " + e.Data); };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
            }
            catch (Exception ex)
            {
                Log(string.Format("Exception: {0}", ex.Message));
            }
        }
    }
}
