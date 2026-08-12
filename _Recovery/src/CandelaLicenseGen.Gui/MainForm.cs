using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CandelaLicenseGen.Gui
{
    public class MainForm : Form
    {
        private TextBox txtMac1 = new TextBox();
        private TextBox txtMac2 = new TextBox();
        private TextBox txtMbId = new TextBox();
        private DateTimePicker dtpExpiry = new DateTimePicker();
        private ComboBox cmbVersion = new ComboBox();
        private TextBox txtOutput = new TextBox();
        private Label lblStatus = new Label();

        public MainForm()
        {
            BuildUi();
            WireEvents();
            DetectThisPc();
        }

        private void BuildUi()
        {
            Text = "Candela License Generator";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(660, 560);
            Font = new Font("Segoe UI", 9f);

            var grpPc = new GroupBox { Text = "PC binding (fill from client's Fingerprint, or use This PC)", Left = 12, Top = 10, Width = 636, Height = 150 };
            grpPc.Controls.Add(MkLabel("MAC address 1:", 14, 28));
            grpPc.Controls.Add(MkLabel("MAC address 2:", 14, 62));
            grpPc.Controls.Add(MkLabel("Motherboard / HDD serial:", 14, 96));
            txtMac1.CharacterCasing = CharacterCasing.Upper; txtMac1.SetBounds(210, 25, 140, 25); grpPc.Controls.Add(txtMac1);
            txtMac2.CharacterCasing = CharacterCasing.Upper; txtMac2.SetBounds(210, 59, 140, 25); grpPc.Controls.Add(txtMac2);
            txtMbId.SetBounds(210, 93, 300, 25); grpPc.Controls.Add(txtMbId);
            var btnDetect = new Button { Text = "Detect this PC", Left = 522, Top = 24, Width = 100, Height = 30 };
            btnDetect.Click += (s, e) => DetectThisPc();
            var btnPasteFp = new Button { Text = "Paste fingerprint…", Left = 522, Top = 58, Width = 100, Height = 30 };
            btnPasteFp.Click += PasteFingerprint;
            grpPc.Controls.Add(btnDetect); grpPc.Controls.Add(btnPasteFp);

            var grpLic = new GroupBox { Text = "License options", Left = 12, Top = 168, Width = 636, Height = 76 };
            grpLic.Controls.Add(MkLabel("Expiry date:", 14, 32));
            dtpExpiry.Format = DateTimePickerFormat.Custom; dtpExpiry.CustomFormat = "yyyy-MM-dd";
            dtpExpiry.MinDate = DateTime.Today; dtpExpiry.MaxDate = new DateTime(9998, 12, 31);
            dtpExpiry.Value = new DateTime(9998, 12, 31); dtpExpiry.SetBounds(110, 29, 120, 25);
            var btnLifetime = new Button { Text = "Lifetime", Left = 240, Top = 28, Width = 80, Height = 27 };
            btnLifetime.Click += (s, e) =>
            {
                // Candela accepts the date as text (Convert.ToDateTime) so 9999-12-31 is fine in the
                // generated value even though DateTimePicker itself caps at 9998.
                dtpExpiry.CustomFormat = "'9999-12-31'";
                dtpExpiry.Format = DateTimePickerFormat.Custom;
            };
            grpLic.Controls.Add(MkLabel("Build:", 340, 32));
            cmbVersion.DropDownStyle = ComboBoxStyle.DropDownList; cmbVersion.Items.AddRange(new object[] { "Full", "Trial" });
            cmbVersion.SelectedIndex = 0; cmbVersion.SetBounds(390, 29, 100, 25);
            grpLic.Controls.Add(dtpExpiry); grpLic.Controls.Add(btnLifetime); grpLic.Controls.Add(cmbVersion);

            txtOutput.Multiline = true; txtOutput.ReadOnly = true; txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Font = new Font("Consolas", 9.5f); txtOutput.SetBounds(12, 296, 636, 190);

            var btnGenerate = new Button { Text = "GENERATE LICENSE", Left = 12, Top = 252, Width = 180, Height = 34, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGenerate.Click += Generate;
            var btnSave = new Button { Text = "Save key file…", Left = 204, Top = 252, Width = 120, Height = 34 };
            btnSave.Click += SaveKey;
            var btnVerify = new Button { Text = "Verify key file…", Left = 336, Top = 252, Width = 120, Height = 34 };
            btnVerify.Click += VerifyKey;
            var btnCopy = new Button { Text = "Copy SQL", Left = 468, Top = 252, Width = 120, Height = 34 };
            btnCopy.Click += CopySql;
            lblStatus.SetBounds(12, 496, 636, 24); lblStatus.ForeColor = Color.DarkSlateBlue;

            Controls.Add(grpPc); Controls.Add(grpLic); Controls.Add(btnGenerate);
            Controls.Add(btnSave); Controls.Add(btnVerify); Controls.Add(btnCopy);
            Controls.Add(txtOutput); Controls.Add(lblStatus);
        }

        private Label MkLabel(string text, int x, int y) { return new Label { Text = text, Left = x, Top = y, AutoSize = true }; }

        private void WireEvents() { }

        private void DetectThisPc()
        {
            var macs = Fingerprint.GetMacs();
            txtMac1.Text = macs.Length > 0 ? macs[0] : "";
            txtMac2.Text = macs.Length > 1 ? macs[1] : "";
            txtMbId.Text = Fingerprint.GetMotherboardId();
            lblStatus.Text = "Detected this PC's fingerprint fields.";
        }

        private void PasteFingerprint(object sender, EventArgs e)
        {
            string input = Prompt("Paste encrypted fingerprint hex:", "Fingerprint");
            if (string.IsNullOrWhiteSpace(input)) { return; }
            try
            {
                string[] parts = CandelaCrypto.Decrypt(input.Trim()).Split(',').Select(p => p.Trim()).ToArray();
                txtMac1.Text = parts.ElementAtOrDefault(0) ?? "";
                txtMac2.Text = parts.ElementAtOrDefault(1) ?? "";
                txtMbId.Text = parts.ElementAtOrDefault(2) ?? "";
                lblStatus.Text = "Fingerprint decoded into fields.";
            }
            catch (Exception ex) { MessageBox.Show("Could not decode fingerprint: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Generate(object sender, EventArgs e)
        {
            try
            {
                string mac1 = txtMac1.Text.Trim(), mac2 = txtMac2.Text.Trim(), mbid = txtMbId.Text.Trim();
                if (mac1.Length == 0 && mac2.Length == 0 && mbid.Length == 0) { MessageBox.Show("Enter at least one binding value (MAC or serial).", "Missing data"); return; }
                string[] keyLines = { CandelaCrypto.Encrypt(mac1), CandelaCrypto.Encrypt(mac2), CandelaCrypto.Encrypt(mbid), CandelaCrypto.Encrypt(mbid) };
                string expiryText = dtpExpiry.CustomFormat.Contains("9999") ? "9999-12-31" : dtpExpiry.Value.ToString("yyyy-MM-dd");
                string expiryHex = CandelaCrypto.Encrypt(expiryText);
                string versionHex = CandelaCrypto.Encrypt(cmbVersion.SelectedItem.ToString() == "Trial" ? "Trial" : "1");

                txtOutput.Text =
                    "REGISTRATION KEY (4 lines):" + Environment.NewLine + string.Join(Environment.NewLine, keyLines) + Environment.NewLine + Environment.NewLine +
                    "CandelaLED (expiry " + expiryText + "):" + Environment.NewLine + expiryHex + Environment.NewLine + Environment.NewLine +
                    "Version (" + cmbVersion.SelectedItem + "):" + Environment.NewLine + versionHex;
                lblStatus.Text = "License generated. Save the key file and/or copy the SQL.";
            }
            catch (Exception ex) { MessageBox.Show("Generation failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void SaveKey(object sender, EventArgs e)
        {
            string[] lines = txtOutput.Lines.Skip(1).Take(4).Where(l => l.Trim().Length > 0).ToArray();
            if (lines.Length != 4) { MessageBox.Show("Generate a license first.", "Nothing to save"); return; }
            using (var dlg = new SaveFileDialog { Filter = "Key file|*.txt", FileName = "CandelaKey.txt" })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    File.WriteAllLines(dlg.FileName, lines);
                    lblStatus.Text = "Key saved to " + dlg.FileName;
                }
            }
        }

        private void VerifyKey(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "Key file|*.txt|All files|*.*" })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) { return; }
                try
                {
                    var lines = File.ReadAllLines(dlg.FileName).Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
                    if (lines.Length < 4) { MessageBox.Show("Key file must contain 4 lines.", "Invalid"); return; }
                    string kMac1 = CandelaCrypto.Decrypt(lines[0]);
                    string kMac2 = CandelaCrypto.Decrypt(lines[1]);
                    string kMb = CandelaCrypto.Decrypt(lines[2]);
                    bool ok = (txtMac1.Text.Trim().Length > 0 && txtMac1.Text.Trim() == kMac1)
                           || (txtMac2.Text.Trim().Length > 0 && txtMac2.Text.Trim() == kMac2)
                           || (txtMbId.Text.Trim().Length > 0 && txtMbId.Text.Trim() == kMb);
                    MessageBox.Show("Key decrypts to:\nMAC1=" + kMac1 + "\nMAC2=" + kMac2 + "\nSerial=" + kMb + "\n\n" +
                        (ok ? "MATCHES the entered PC values." : "Does NOT match the entered PC values."),
                        ok ? "VALID" : "Not valid", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }
                catch (Exception ex) { MessageBox.Show("Verify failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void CopySql(object sender, EventArgs e)
        {
            var lines = txtOutput.Lines;
            string expiry = lines.FirstOrDefault(l => l.Trim().Length == 32 && lines[Array.IndexOf(lines, l) - 1].StartsWith("CandelaLED"));
            string version = lines.FirstOrDefault(l => l.Trim().Length == 32 && lines[Array.IndexOf(lines, l) - 1].StartsWith("Version"));
            if (expiry == null || version == null) { MessageBox.Show("Generate a license first."); return; }
            string sql = "UPDATE tblRCMSConfiguration SET config_value = '" + expiry.Trim() + "' WHERE config_name = 'CandelaLED';\r\n" +
                         "UPDATE tblRCMSConfiguration SET config_value = '" + version.Trim() + "' WHERE config_name = 'Version';";
            Clipboard.SetText(sql);
            lblStatus.Text = "SQL copied to clipboard.";
        }

        private string Prompt(string text, string title)
        {
            using (var f = new Form { Text = title, Width = 460, Height = 160, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                var tb = new TextBox { Left = 12, Top = 12, Width = 420 };
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 350, Top = 46, Width = 82 };
                var lbl = new Label { Text = text, Left = 12, Top = 44, AutoSize = true };
                f.Controls.Add(tb); f.Controls.Add(ok); f.Controls.Add(lbl);
                f.AcceptButton = ok;
                return f.ShowDialog(this) == DialogResult.OK ? tb.Text : null;
            }
        }
    }
}
