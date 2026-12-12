using System;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	public partial class AdminDashboardForm : Form
	{
		private enum AdminModule
		{
			AccountRegistration,
			AdministratorManagement,
			UserManagement,
			TransactionMonitoring,
			AuthorizationHistory,
			ActivityLogs
		}

		private int? userId;
		private string? fullName;
		private Form? embeddedModule;
		private AdminModule? displayedModule;

		internal int? UserId => userId;
		internal bool IsSigningOut { get; private set; }

		public AdminDashboardForm(int userId, string fullName)
		{
			InitializeComponent();
			this.userId = userId;
			this.fullName = fullName;
			lblWelcome.Text = $"Welcome, {fullName}";
			SetActiveNavigationButton(btnDashboardOverview);
			FormClosed += AdminDashboardForm_FormClosed;
		}

		internal static IWin32Window GetDialogOwner(Form moduleForm)
		{
			for (Control? parent = moduleForm.Parent; parent is not null; parent = parent.Parent)
			{
				if (parent is Form form)
					return form;
			}

			return moduleForm;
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

			if (button == btnAccountRegistration)
				ShowModule(AdminModule.AccountRegistration);
			else if (button == btnAdministratorManagement)
				ShowModule(AdminModule.AdministratorManagement);
			else if (button == btnUserManagement)
				ShowModule(AdminModule.UserManagement);
			else if (button == btnTransactionMonitoring)
				ShowModule(AdminModule.TransactionMonitoring);
			else if (button == btnAuthorizationHistory)
				ShowModule(AdminModule.AuthorizationHistory);
			else if (button == btnActivityLogs)
				ShowModule(AdminModule.ActivityLogs);
			else
				MessageBox.Show(this,
					$"{button.Text} will be implemented in a later phase.",
					"Coming Later",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
		}

		private void ShowModule(AdminModule module)
		{
			if (!userId.HasValue)
				return;

			if (displayedModule == module && embeddedModule is { IsDisposed: false })
			{
				SetActiveNavigationButton(GetNavigationButton(module));
				return;
			}

			Form nextModule = module switch
			{
				AdminModule.AccountRegistration => new AccountRegistrationForm(userId.Value),
				AdminModule.AdministratorManagement => new AdministratorManagementForm(userId.Value),
				AdminModule.UserManagement => new UserManagementForm(userId.Value),
				AdminModule.TransactionMonitoring => new TransactionMonitoringForm(userId.Value),
				AdminModule.AuthorizationHistory => new DepositAuthorizationHistoryForm(userId.Value),
				AdminModule.ActivityLogs => new SystemActivityLogsForm(),
				_ => throw new ArgumentOutOfRangeException(nameof(module))
			};

			DisposeEmbeddedModule();
			nextModule.TopLevel = false;
			nextModule.FormBorderStyle = FormBorderStyle.None;
			nextModule.Dock = DockStyle.Fill;
			nextModule.FormClosed += EmbeddedModule_FormClosed;
			pnlContent.Padding = Padding.Empty;
			SetOverviewControlsVisible(false);
			pnlContent.Controls.Add(nextModule);
			embeddedModule = nextModule;
			displayedModule = module;
			SetActiveNavigationButton(GetNavigationButton(module));
			nextModule.Show();
			nextModule.BringToFront();
		}

		private Button GetNavigationButton(AdminModule module)
		{
			return module switch
			{
				AdminModule.AccountRegistration => btnAccountRegistration,
				AdminModule.AdministratorManagement => btnAdministratorManagement,
				AdminModule.UserManagement => btnUserManagement,
				AdminModule.TransactionMonitoring => btnTransactionMonitoring,
				AdminModule.AuthorizationHistory => btnAuthorizationHistory,
				AdminModule.ActivityLogs => btnActivityLogs,
				_ => throw new ArgumentOutOfRangeException(nameof(module))
			};
		}

		private void ShowDashboardOverview()
		{
			DisposeEmbeddedModule();
			pnlContent.Padding = new Padding(36);
			lblContentTitle.Text = "Dashboard Overview";
			lblContentMessage.Text = $"Welcome, {fullName}. Select a module from the navigation menu.";
			SetOverviewControlsVisible(true);
			SetActiveNavigationButton(btnDashboardOverview);
		}

		private void SetOverviewControlsVisible(bool visible)
		{
			lblPageTitle.Visible = visible;
			lblWelcome.Visible = visible;
			lblContentTitle.Visible = visible;
			lblContentMessage.Visible = visible;
		}

		private void SetActiveNavigationButton(Button activeButton)
		{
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
				button.BackColor = isActive ? Color.FromArgb(7, 57, 113) : Color.White;
				button.ForeColor = isActive ? Color.White : Color.FromArgb(7, 57, 113);
			}
		}

		private void EmbeddedModule_FormClosed(object? sender, FormClosedEventArgs e)
		{
			if (!ReferenceEquals(sender, embeddedModule))
				return;

			if (embeddedModule is not null)
				pnlContent.Controls.Remove(embeddedModule);
			embeddedModule = null;
			displayedModule = null;
			ShowDashboardOverview();
		}

		private void DisposeEmbeddedModule()
		{
			Form? module = embeddedModule;
			embeddedModule = null;
			displayedModule = null;
			if (module is null)
				return;

			module.FormClosed -= EmbeddedModule_FormClosed;
			pnlContent.Controls.Remove(module);
			module.Dispose();
		}

		private void AdminDashboardForm_FormClosed(object? sender, FormClosedEventArgs e)
		{
			DisposeEmbeddedModule();
		}

		private void btnSignOut_Click(object sender, EventArgs e)
		{
			var result = MessageBox.Show(this,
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
				DisposeEmbeddedModule();
				Close();
			}
		}
	}
}
