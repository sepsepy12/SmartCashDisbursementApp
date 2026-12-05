using System;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
    public partial class DashboardForm : Form
    {
        private int userId;
        private string fullName;
        public string Role { get; }
        internal bool IsSigningOut { get; private set; }

        public DashboardForm(int userId, string fullName, string role)
        {
            InitializeComponent();
            this.userId = userId;
            this.fullName = fullName;
            Role = role;
            lblSubtitle.Text = "MAIN MENU - PLEASE SELECT AN OPTION";
            lblWelcome.Text = $"Welcome, {fullName}";
            Resize += DashboardForm_Resize;
            ApplyResponsiveLayout();
            UpdateDateTime();
            clockTimer.Start();
        }

        private void btnCashDeposit_Click(object sender, EventArgs e)
        {
            this.Hide();
            var deposit = new DepositForm(userId);
            deposit.FormClosed += (s, args) => this.Show();
            deposit.Show();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to sign out?",
                "Sign Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                EndSession();
        }

        private void btnCashWithdrawal_Click(object sender, EventArgs e)
        {
            this.Hide();
            var withdraw = new WithdrawalForm(userId, EndSession);
            withdraw.FormClosed += (s, args) => this.Show();
            withdraw.Show();
        }

        internal void EndSession()
        {
            IsSigningOut = true;
            Close();
        }

        private void btnBudgetingCounseling_Click(object sender, EventArgs e)
        {
            this.Hide();
            var counseling = new BudgetingCounselingForm(userId);
            counseling.FormClosed += (s, args) => this.Show();
            counseling.Show();
        }

        private void pnlOptionA_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void DashboardForm_Resize(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (pnlMain == null || lblTitle == null || lblSubtitle == null || lblWelcome == null || pnlHeader == null || pnlFooter == null)
                return;

            pnlMain.Left = Math.Max(24, (ClientSize.Width - pnlMain.Width) / 2);
            lblTitle.Left = Math.Max(24, (ClientSize.Width - lblTitle.Width) / 2);
            lblSubtitle.Left = Math.Max(24, (ClientSize.Width - lblSubtitle.Width) / 2);
            lblWelcome.Left = Math.Max(24, (ClientSize.Width - lblWelcome.Width) / 2);

            int contentTop = pnlHeader.Bottom + 28;
            lblTitle.Top = contentTop;
            lblSubtitle.Top = lblTitle.Bottom + 8;
            lblWelcome.Top = lblSubtitle.Bottom + 4;
            pnlMain.Top = lblWelcome.Bottom + 18;
        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            clockTimer.Stop();
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt");
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }
    }
}
