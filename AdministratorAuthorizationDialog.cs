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
            Shown += (_, _) => txtRfidUid.Focus();
            FormClosed += (_, _) => ArduinoRfidReader.Shared.CardScanned -= RfidReader_CardScanned;
		}

		internal void TakeCredentials(out string rfidUid, out string pin)
		{
            rfidUid = RfidUidNormalizer.Normalize(txtRfidUid.Text);
			pin = txtPin.Text.Trim();
			txtRfidUid.Clear();
			txtPin.Clear();
		}

        private void RfidReader_CardScanned(string uid)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed)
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
