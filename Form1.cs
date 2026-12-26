using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SmartCashDisbursementApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ArduinoRfidReader.Shared.CardScanned += RfidReader_CardScanned;
            ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
            FormClosed += (_, _) =>
            {
                clockTimer.Stop();
                ArduinoRfidReader.Shared.Dispose();
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                ArduinoRfidReader.Shared.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"The RFID reader could not be opened on {ArduinoRfidReader.Shared.PortName}.\n\n" +
                    "Close Arduino Serial Monitor and check the USB connection/COM port. " +
                    "You can still enter the UID manually.\n\n" + ex.Message,
                    "RFID Reader Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            UpdatePinIndicators();
            UpdateDateTime();
            clockTimer.Start();
            txtRfidUid.Focus();
        }

        private void Keypad_KeyPressed(char key)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(() =>
                {
                    // The login form stays alive but hidden while other forms are open.
                    if (IsDisposed || !Visible)
                        return;

                    if (key >= '0' && key <= '9')
                    {
                        AddPinDigit(key);
                    }
                    else if (key == '*')
                    {
                        RemoveLastPinDigit();
                    }
                    else if (key == '#')
                    {
                        btnLogin.PerformClick();
                    }
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void RfidReader_CardScanned(string uid)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed || !Visible)
                        return;

                    txtRfidUid.Text = uid;
                    lblRfidStatus.Text = "RFID CARD READ - ENTER YOUR PIN";
                    txtPin.Clear();
                    txtPin.Focus();
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string rfidUid = RfidUidNormalizer.Normalize(txtRfidUid.Text);
            string enteredPin = txtPin.Text.Trim();

            if (!RfidUidNormalizer.IsValid(rfidUid))
            {
                MessageBox.Show("Scan a registered RFID card or enter a valid hexadecimal RFID UID.",
                    "Invalid RFID UID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRfidUid.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(enteredPin))
            {
                MessageBox.Show("Please enter your PIN.", "PIN Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPin.Focus();
                return;
            }

            int authenticatedUserId = 0;
            string authenticatedFullName = string.Empty;
            string? authenticatedRole = null;
            bool loginSucceeded = false;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    const string sql = @"SELECT id, password_hash, full_name, role, is_active
                                         FROM users
                                         WHERE rfid_uid = @uid";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", rfidUid);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = reader.GetInt32("id");
                                string storedHash = reader.GetString("password_hash");
                                string fullName = reader.GetString("full_name");
                                string? role = reader["role"] is DBNull
                                    ? null
                                    : Convert.ToString(reader["role"]);
                                bool isActive = reader["is_active"] is not DBNull &&
                                                Convert.ToBoolean(reader["is_active"]);

                                if (!BCrypt.Net.BCrypt.Verify(enteredPin, storedHash))
                                {
                                    MessageBox.Show("Incorrect PIN.", "Login Failed",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else if (!isActive)
                                {
                                    MessageBox.Show("This account is inactive. Please contact an administrator.",
                                        "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else if (role != "user" && role != "admin")
                                {
                                    MessageBox.Show("This account has an invalid role and cannot log in.",
                                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                                else
                                {
                                    authenticatedUserId = userId;
                                    authenticatedFullName = fullName;
                                    authenticatedRole = role;
                                    loginSucceeded = true;
                                }
                            }
                            else
                            {
                                MessageBox.Show("RFID card not recognized.", "Login Failed",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }

                    if (loginSucceeded && authenticatedRole == "admin")
                    {
                        SystemActivityLogger.Log(conn, authenticatedUserId, "ADMIN_LOGIN",
                            null, "Administrator signed in.");
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Database Error:\n{ex.Message}\n\nError Code: {ex.Number}",
                    "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Application Error:\n{ex.Message}",
                    "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!loginSucceeded)
                return;

            Hide();

            Form dashboard = authenticatedRole == "admin"
                ? new AdminDashboardForm(authenticatedUserId, authenticatedFullName)
                : new DashboardForm(authenticatedUserId, authenticatedFullName, authenticatedRole!);

            dashboard.FormClosed += (s, args) =>
            {
                bool isSigningOut =
                    dashboard is AdminDashboardForm adminDashboard
                        ? adminDashboard.IsSigningOut
                        : dashboard is DashboardForm userDashboard &&
                          userDashboard.IsSigningOut;

                if (isSigningOut)
                {
                    txtRfidUid.Clear();
                    txtPin.Clear();
                    WindowState = FormWindowState.Maximized;
                    Show();
                    Activate();
                    txtRfidUid.Focus();
                }
                else
                {
                    Close();
                }
            };

            dashboard.Show();
        }

        private void txtRfidUid_TextChanged(object sender, EventArgs e)
        {
            lblRfidStatus.Text = string.IsNullOrWhiteSpace(txtRfidUid.Text)
                ? "WAITING FOR RFID CARD"
                : "UID ENTERED - ENTER YOUR PIN";
        }

        private void txtPin_TextChanged(object sender, EventArgs e)
        {
            UpdatePinIndicators();
        }

        private void keypadButton_Click(object sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not string key)
                return;

            if (key.Length == 1 && key[0] >= '0' && key[0] <= '9')
                AddPinDigit(key[0]);
            else if (key == "BACKSPACE")
                RemoveLastPinDigit();
            else if (key == "CLEAR")
                txtPin.Clear();
            else if (key == "ENTER")
                btnLogin.PerformClick();
        }

        private void AddPinDigit(char digit)
        {
            if (digit >= '0' && digit <= '9' && txtPin.TextLength < txtPin.MaxLength)
            {
                txtPin.SelectionStart = txtPin.TextLength;
                txtPin.AppendText(digit.ToString());
            }
        }

        private void RemoveLastPinDigit()
        {
            if (txtPin.TextLength > 0)
                txtPin.Text = txtPin.Text.Substring(0, txtPin.TextLength - 1);
        }

        private void UpdatePinIndicators()
        {
            Label[] indicators = { lblPinIndicator1, lblPinIndicator2, lblPinIndicator3, lblPinIndicator4 };
            for (int i = 0; i < indicators.Length; i++)
            {
                bool filled = i < txtPin.TextLength;
                indicators[i].Text = filled ? "●" : "○";
                indicators[i].ForeColor = filled ? Color.FromArgb(8, 80, 145) : Color.FromArgb(150, 165, 180);
            }
        }

        private Button CreateKeypadButton(string text, string key, Point location, Size size, bool primary = false)
        {
            var button = new Button
            {
                Text = text,
                Tag = key,
                Location = location,
                Size = size,
                BackColor = primary ? Color.FromArgb(8, 80, 145) : Color.White,
                ForeColor = primary ? Color.White : Color.FromArgb(8, 39, 78),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", primary ? 10F : 13F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                TabStop = false
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(190, 205, 220);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = primary
                ? Color.FromArgb(13, 96, 165)
                : Color.FromArgb(239, 244, 249);
            if (primary)
                button.Click += btnLogin_Click;
            else
                button.Click += keypadButton_Click;
            return button;
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt");
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void pnlMain_Resize(object sender, EventArgs e)
        {
            pnlContent.Location = new Point(
                Math.Max(0, (pnlMain.ClientSize.Width - pnlContent.Width) / 2),
                Math.Max(0, (pnlMain.ClientSize.Height - pnlContent.Height) / 2));
        }

        private void pnlRfidIllustration_Paint(object sender, PaintEventArgs e)
        {
            var graphics = e.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var wavePen = new Pen(Color.FromArgb(8, 80, 145), 4F);
            using var cardBrush = new SolidBrush(Color.FromArgb(8, 80, 145));
            using var chipBrush = new SolidBrush(Color.FromArgb(164, 213, 255));

            int centerX = pnlRfidIllustration.Width / 2;
            graphics.DrawArc(wavePen, centerX - 57, 15, 114, 92, 215, 110);
            graphics.DrawArc(wavePen, centerX - 42, 30, 84, 70, 215, 110);
            graphics.DrawArc(wavePen, centerX - 26, 45, 52, 48, 215, 110);
            graphics.FillRectangle(cardBrush, centerX - 24, 73, 70, 44);
            graphics.FillRectangle(chipBrush, centerX - 13, 84, 18, 20);
        }
    }
}