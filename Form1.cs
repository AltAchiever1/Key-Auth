using System.Net.Http;
using System.Linq;
using System.Diagnostics;
using System.Windows.Forms;

namespace Auth_Check
{
    public partial class Form1 : Form
    {
        // For This You Can Use Either A GitHub Raw Link (Not Recommended) Or A API EndPoint That Returns A List Of Keys (Recommended)
        private const string KeysUrl = "https://raw.githubusercontent.com/AltAchiever1/Just-The-Key-Auth-Keys/refs/heads/main/Keys.txt";

        // List of blacklisted process names
        // Just Stops People Reading Strings From Memory
        private readonly string[] blacklistedProcesses = { 
            "CheatEngine", "cheatengine-x86_64", "cheatengine-i386", 
            "x64dbg", "x32dbg", "ollydbg", "idag", "idag64", 
            "ProcessHacker", "pestudio", "httpdebugger" 
        };

        private System.Windows.Forms.Timer antiDebugTimer;

        public Form1()
        {
            InitializeComponent();
            InitializeAntiDebug();
        }

        private void InitializeAntiDebug()
        {
            CheckForBlacklistedProcesses();

            antiDebugTimer = new System.Windows.Forms.Timer();
            antiDebugTimer.Interval = 2000; 
            antiDebugTimer.Tick += (s, e) => CheckForBlacklistedProcesses();
            antiDebugTimer.Start();
        }

        private void CheckForBlacklistedProcesses()
        {
            foreach (var processName in blacklistedProcesses)
            {
                if (Process.GetProcessesByName(processName).Length > 0)
                {
                    MessageBox.Show($"Malicious software detected: {processName}. The application will now close.", 
                        "Security Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Process.GetCurrentProcess().Kill();
                }
            }
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            CheckForBlacklistedProcesses();

            string inputKey = txtKey.Text.Trim();

            if (string.IsNullOrEmpty(inputKey))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Status: Please enter a key.";
                return;
            }

            lblStatus.ForeColor = Color.Black;
            lblStatus.Text = "Status: Checking...";
            btnCheck.Enabled = false;

            try
            {
                if (KeysUrl.Contains("username/repo"))
                {
                    lblStatus.ForeColor = Color.OrangeRed;
                    lblStatus.Text = "Status: Please update KeysUrl in code!";
                    return;
                }

                using (HttpClient client = new HttpClient())
                {
                    string content = await client.GetStringAsync(KeysUrl);
                    
                    string[] validKeys = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                    bool isValid = validKeys.Any(k => k.Trim().Equals(inputKey, StringComparison.OrdinalIgnoreCase));

                    if (isValid)
                    {
                        lblStatus.ForeColor = Color.Green;
                        lblStatus.Text = "Status: Success!";
                    }
                    else
                    {
                        lblStatus.ForeColor = Color.Red;
                        lblStatus.Text = "Status: Invalid!";
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = $"Status: Error ({ex.Message})";
            }
            finally
            {
                btnCheck.Enabled = true;
            }
        }
    }
}
