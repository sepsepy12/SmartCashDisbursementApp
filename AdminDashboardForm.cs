using System;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	public partial class AdminDashboardForm : Form
	{
		private int? userId;
		private string? fullName;
		private Form? activeModule;
		private bool replacingModule;

		internal int? UserId => userId;
		internal bool IsSigningOut { get; private set; }

		public AdminDashboardForm(int userId, string fullName)
		{
			InitializeComponent();
			this.userId = userId;
			this.fullName = fullName;
			lblWelcome.Text = $"Welcome, {fullName}";
			SetActiveNavigationButton(btnDashboardOverview);
		}

		private void btnNavigation_Click(object sender, EventArgs e)
		{
			if (sender is not Button button)
				return;

			if (button == btnDashboardOverview)
			{
				ShowDashboardOverview();
				return;
			}

			Form? module = null;
			if (button == btnAccountRegistration && userId.HasValue)
				module = new AccountRegistrationForm(userId.Value);
			else if (button == btnAdministratorManagement && userId.HasValue)
				module = new AdministratorManagementForm(userId.Value);
			else if (button == btnUserManagement && userId.HasValue)
				module = new UserManagementForm(userId.Value);
			else if (button == btnTransactionMonitoring && userId.HasValue)
				module = new TransactionMonitoringForm(userId.Value);
			else if (button == btnAuthorizationHistory && userId.HasValue)
				module = new DepositAuthorizationHistoryForm(userId.Value);
			else if (button == btnActivityLogs)
				module = new SystemActivityLogsForm();

			if (module != null)
			{
				SetActiveNavigationButton(button);
				ShowModule(module);
				return;
			}

			MessageBox.Show(
				$"{button.Text} will be implemented in a later phase.",
				"Coming Later",
				MessageBoxButtons.OK,
				MessageBoxIcon.Information);
		}

		private void ShowModule(Form module)
		{
			CloseActiveModule();

			activeModule = module;
			lblPageTitle.Visible = false;
			lblWelcome.Visible = false;
			lblContentTitle.Visible = false;
			lblContentMessage.Visible = false;
			pnlContent.Padding = Padding.Empty;

			module.TopLevel = false;
			module.FormBorderStyle = FormBorderStyle.None;
			module.WindowState = FormWindowState.Normal;
			module.Dock = DockStyle.Fill;
			module.FormClosed += ActiveModule_FormClosed;
			pnlContent.Controls.Add(module);
			module.Show();
			module.BringToFront();
		}

		private void CloseActiveModule()
		{
			if (activeModule == null)
				return;

			Form module = activeModule;
			activeModule = null;
			replacingModule = true;
			try
			{
				module.FormClosed -= ActiveModule_FormClosed;
				pnlContent.Controls.Remove(module);
				if (!module.IsDisposed)
				{
					module.Close();
					module.Dispose();
				}
			}
			finally
			{
				replacingModule = false;
			}
		}

		private void ActiveModule_FormClosed(object? sender, FormClosedEventArgs e)
		{
			if (replacingModule || sender is not Form closedModule || !ReferenceEquals(activeModule, closedModule))
				return;

			pnlContent.Controls.Remove(closedModule);
			activeModule = null;
			ShowDashboardOverview();
		}

		private void ShowDashboardOverview()
		{
			CloseActiveModule();
			SetActiveNavigationButton(btnDashboardOverview);
			pnlContent.Padding = new Padding(36);
			lblPageTitle.Visible = true;
			lblWelcome.Visible = true;
			lblContentTitle.Visible = true;
			lblContentMessage.Visible = true;
			lblContentTitle.Text = "Dashboard Overview";
			lblContentMessage.Text = $"Welcome, {fullName}. Select a module from the navigation menu.";
			lblPageTitle.BringToFront();
			lblWelcome.BringToFront();
			lblContentTitle.BringToFront();
			lblContentMessage.BringToFront();
		}

		private void SetActiveNavigationButton(Button activeButton)
		{
			Color activeBackColor = Color.FromArgb(7, 57, 113);
			Color activeForeColor = Color.White;
			Color inactiveBackColor = Color.White;
			Color inactiveForeColor = Color.FromArgb(7, 57, 113);

			foreach (Button button in new[]
			{
				btnDashboardOverview,
				btnAccountRegistration,
				btnAdministratorManagement,
				btnUserManagement,
				btnTransactionMonitoring,
				btnAuthorizationHistory,
				btnActivityLogs
			})
			{
				bool isActive = button == activeButton;
				button.BackColor = isActive ? activeBackColor : inactiveBackColor;
				button.ForeColor = isActive ? activeForeColor : inactiveForeColor;
			}
		}

		private void btnSignOut_Click(object sender, EventArgs e)
		{
			var result = MessageBox.Show(
				"Are you sure you want to sign out?",
				"Sign Out",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				try
				{
					using var connection = DatabaseHelper.GetConnection();
					connection.Open();
					SystemActivityLogger.Log(connection, userId!.Value, "ADMIN_SIGN_OUT", null, "Administrator signed out.");
				}
				catch (Exception)
				{
					MessageBox.Show(this,
						"Sign-out could not be completed because the activity could not be recorded. Please try again.",
						"Unable to Sign Out", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				IsSigningOut = true;
				userId = null;
				fullName = null;
				Close();
			}
		}
	}
}
