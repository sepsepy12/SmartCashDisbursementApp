using System.IO.Ports;

namespace SmartCashDisbursementApp
{
    public partial class Form1 : Form
    {
        private const string ArduinoPortName = "COM15";
        private const int ArduinoBaudRate = 9600;
        private SerialPort? arduinoSerialPort;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConnectToArduino();
            txtRfidUid.Focus();
        }

        private void ConnectToArduino()
        {
            try
            {
                arduinoSerialPort = new SerialPort(ArduinoPortName, ArduinoBaudRate)
                {
                    NewLine = "\n",
                    ReadTimeout = 500,
                    DtrEnable = false
                };

                arduinoSerialPort.DataReceived += ArduinoSerialPort_DataReceived;
                arduinoSerialPort.Open();
            }
            catch (Exception ex)
            {
                arduinoSerialPort?.Dispose();
                arduinoSerialPort = null;

                MessageBox.Show(
                    $"The RFID reader could not be connected on {ArduinoPortName}.\n\n" +
                    "Check that the Arduino is connected, the COM port is correct, and the Arduino Serial Monitor is closed. " +
                    "You can still enter the RFID UID manually.\n\n" +
                    $"Details: {ex.Message}",
                    "Arduino Connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ArduinoSerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string line = arduinoSerialPort?.ReadLine().Trim() ?? string.Empty;
                string uid = NormalizeArduinoUid(line);

                if (uid.Length == 0 || IsDisposed || !IsHandleCreated)
                    return;

                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed)
                        return;

                    txtRfidUid.Text = uid;
                    txtPin.Clear();
                    txtPin.Focus();
                }));
            }
            catch (TimeoutException)
            {
                // Ignore incomplete serial lines; the next complete line will be handled.
            }
            catch (InvalidOperationException)
            {
                // The serial port may be closing while the form is shutting down.
            }
            catch (IOException)
            {
                // Ignore a transient serial read failure. Reconnect by restarting the app.
            }
        }

        private static string NormalizeArduinoUid(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return string.Empty;

            string value = line.Trim();

            if (value.StartsWith("UID:", StringComparison.OrdinalIgnoreCase))
                value = value.Substring(4);
            else if (value.StartsWith("CARD UID:", StringComparison.OrdinalIgnoreCase))
                value = value.Substring(9);
            else if (value.Contains(':'))
                return string.Empty;

            value = value.Replace("0x", string.Empty, StringComparison.OrdinalIgnoreCase);
            value = new string(value.Where(Uri.IsHexDigit).ToArray()).ToUpperInvariant();

            // A UID must contain complete bytes. Ignore status messages and malformed lines.
            if (value.Length < 8 || value.Length > 20 || value.Length % 2 != 0)
                return string.Empty;

            return value;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (arduinoSerialPort != null)
            {
                arduinoSerialPort.DataReceived -= ArduinoSerialPort_DataReceived;

                try
                {
                    if (arduinoSerialPort.IsOpen)
                        arduinoSerialPort.Close();
                }
                catch (IOException)
                {
                    // The device may already have been disconnected.
                }
                finally
                {
                    arduinoSerialPort.Dispose();
                    arduinoSerialPort = null;
                }
            }

            base.OnFormClosing(e);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string rfidUid = txtRfidUid.Text
                .Replace(" ", string.Empty)
                .Trim()
                .ToUpperInvariant();
            string enteredPin = txtPin.Text.Trim();

            if (string.IsNullOrEmpty(rfidUid) || string.IsNullOrEmpty(enteredPin))
            {
                MessageBox.Show("Please scan your RFID card and enter your PIN.");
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
                    string sql = "SELECT id, password_hash, full_name, role, is_active FROM users WHERE rfid_uid = @uid";
                    using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", rfidUid);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = reader.GetInt32("id");
                                string storedHash = reader.GetString("password_hash");
                                string fullName = reader.GetString("full_name");
                                string? role = reader["role"] is DBNull ? null : Convert.ToString(reader["role"]);
                                bool isActive = reader["is_active"] is not DBNull && Convert.ToBoolean(reader["is_active"]);

                                if (BCrypt.Net.BCrypt.Verify(enteredPin, storedHash))
                                {
                                    if (!isActive)
                                    {
                                        MessageBox.Show("This account is inactive. Please contact an administrator.");
                                    }
                                    else if (role != "user" && role != "admin")
                                    {
                                        MessageBox.Show("This account has an invalid role and cannot log in.");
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
                                    MessageBox.Show("Incorrect PIN.");
                                }
                            }
                            else
                            {
                                MessageBox.Show("RFID card not recognized.");
                            }
                        }
                    }

                    if (loginSucceeded && authenticatedRole == "admin")
                        SystemActivityLogger.Log(conn, authenticatedUserId, "ADMIN_LOGIN", null, "Administrator signed in.");
                }
            }
            catch (MySql.Data.MySqlClient.MySqlException)
            {
                MessageBox.Show("The login could not be completed because of a database error. Please try again.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception)
            {
                MessageBox.Show("The login could not be completed. Please try again.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!loginSucceeded)
                return;

            this.Hide();
            Form dashboard = authenticatedRole == "admin"
                ? new AdminDashboardForm(authenticatedUserId, authenticatedFullName)
                : new DashboardForm(authenticatedUserId, authenticatedFullName, authenticatedRole!);
            dashboard.FormClosed += (s, args) =>
            {
                bool isSigningOut = dashboard is AdminDashboardForm adminDashboard
                    ? adminDashboard.IsSigningOut
                    : dashboard is DashboardForm userDashboard && userDashboard.IsSigningOut;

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