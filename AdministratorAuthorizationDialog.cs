using System;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
    public partial class AdministratorAuthorizationDialog : Form
    {
        public AdministratorAuthorizationDialog()
        {
            InitializeComponent();
            ArduinoRfidReader.Shared.CardScanned += RfidReader_CardScanned;
            ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
            Shown += (_, _) => txtRfidUid.Focus();
            FormClosed += (_, _) =>
            {
                ArduinoRfidReader.Shared.CardScanned -= RfidReader_CardScanned;
                ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
            };
        }

        internal void TakeCredentials(out string rfidUid, out string pin)
        {
            rfidUid = RfidUidNormalizer.Normalize(txtRfidUid.Text);
            pin = txtPin.Text.Trim();
            txtRfidUid.Clear();
            txtPin.Clear();
        }

        private void Keypad_KeyPressed(char key)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed || !Visible)
                        return;

                    if (key >= '0' && key <= '9')
                    {
                        if (txtPin.Text.Length < txtPin.MaxLength)
                            txtPin.AppendText(key.ToString());
                    }
                    else if (key == '*')
                    {
                        btnCancel.PerformClick();
                    }
                    else if (key == 'D')
                    {
                        btnClear.PerformClick();
                    }
                    else if (key == '#')
                    {
                        btnAuthorize.PerformClick();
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRfidUid.Clear();
            txtPin.Clear();
            txtRfidUid.Focus();
        }

        private void btnAuthorize_Click(object sender, EventArgs e)
        {
            if (!RfidUidNormalizer.IsValid(txtRfidUid.Text) || string.IsNullOrWhiteSpace(txtPin.Text))
            {
                MessageBox.Show(this,
                    "Enter the administrator RFID UID and PIN to continue.",
                    "Credentials Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}