using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	internal static class AdminModuleMessageBox
	{
		internal static DialogResult Show(
			IWin32Window owner,
			string text,
			string caption,
			MessageBoxButtons buttons,
			MessageBoxIcon icon)
		{
			IWin32Window dialogOwner = owner;
			if (owner is Form moduleForm)
			{
				dialogOwner = AdminDashboardForm.GetDialogOwner(moduleForm);
				if (ReferenceEquals(dialogOwner, moduleForm) && !moduleForm.Visible && Form.ActiveForm is Form activeForm)
					dialogOwner = activeForm;
			}

			return System.Windows.Forms.MessageBox.Show(dialogOwner, text, caption, buttons, icon);
		}
	}
}
