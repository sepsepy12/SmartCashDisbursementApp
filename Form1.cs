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
            FormClosed += (_, _) => ArduinoRfidReader.Shared.Dispose();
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
                        if (txtPin.Text.Length < txtPin.MaxLength)
                            txtPin.AppendText(key.ToString());
                    }
                    else if (key == '*' && txtPin.TextLength > 0)
                    {
                        txtPin.Text = txtPin.Text.Substring(0, txtPin.TextLength - 1);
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
                    WindowState = FormWindowState.Normal;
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
        }
    }
}