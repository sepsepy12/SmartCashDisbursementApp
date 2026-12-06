namespace SmartCashDisbursementApp
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                clockTimer?.Stop();
            }

            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			pnlHeader = new Panel();
			pbSchoolIcon = new PictureBox();
			lblAppName = new Label();
			lblAppSubtitle = new Label();
			btnSignOut = new Button();
			lblTitle = new Label();
			lblSubtitle = new Label();
			lblWelcome = new Label();
			pnlTitleRuleLeft = new Panel();
			pnlTitleRuleRight = new Panel();
			pnlMain = new Panel();
			pnlCashDeposit = new Panel();
			lblAIndex = new Label();
			lblCashDepositAssistance = new Label();
			lblAName = new Label();
			pnlCashWithdrawal = new Panel();
			lblBIndex = new Label();
			lblBName = new Label();
			pnlBudgeting = new Panel();
			lblCIndex = new Label();
			lblCName = new Label();
			pnlFooter = new Panel();
			lblSecurity = new Label();
			lblSecuritySubtitle = new Label();
			lblDateTime = new Label();
			clockTimer = new System.Windows.Forms.Timer(components);
			pnlHeader.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pbSchoolIcon).BeginInit();
			pnlMain.SuspendLayout();
			pnlCashDeposit.SuspendLayout();
			pnlCashWithdrawal.SuspendLayout();
			pnlBudgeting.SuspendLayout();
			pnlFooter.SuspendLayout();
			SuspendLayout();
			// 
			// pnlHeader
			// 
			pnlHeader.BackColor = Color.FromArgb(7, 57, 113);
			pnlHeader.Controls.Add(pbSchoolIcon);
			pnlHeader.Controls.Add(lblAppName);
			pnlHeader.Controls.Add(lblAppSubtitle);
			pnlHeader.Controls.Add(btnSignOut);
			pnlHeader.Dock = DockStyle.Top;
			pnlHeader.Location = new Point(0, 0);
			pnlHeader.Name = "pnlHeader";
			pnlHeader.Padding = new Padding(10);
			pnlHeader.Size = new Size(800, 76);
			pnlHeader.TabIndex = 3;
			// 
			// pbSchoolIcon
			// 
			pbSchoolIcon.Image = Properties.Resources.PLMUN_AND_CITCS_icon;
			pbSchoolIcon.Location = new Point(16, 11);
			pbSchoolIcon.Name = "pbSchoolIcon";
			pbSchoolIcon.Size = new Size(64, 54);
			pbSchoolIcon.SizeMode = PictureBoxSizeMode.Zoom;
			pbSchoolIcon.TabIndex = 4;
			pbSchoolIcon.TabStop = false;
			// 
			// lblAppName
			// 
			lblAppName.AutoSize = true;
			lblAppName.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
			lblAppName.ForeColor = Color.White;
			lblAppName.Location = new Point(96, 13);
			lblAppName.Name = "lblAppName";
			lblAppName.Size = new Size(340, 31);
			lblAppName.TabIndex = 0;
			lblAppName.Text = "SMART CASH DISBURSEMENT";
			// 
			// lblAppSubtitle
			// 
			lblAppSubtitle.AutoSize = true;
			lblAppSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			lblAppSubtitle.ForeColor = Color.FromArgb(164, 213, 255);
			lblAppSubtitle.Location = new Point(98, 42);
			lblAppSubtitle.Name = "lblAppSubtitle";
			lblAppSubtitle.Size = new Size(171, 20);
			lblAppSubtitle.TabIndex = 1;
			lblAppSubtitle.Text = "BUDGETING MACHINE";
			// 
			// btnSignOut
			// 
			btnSignOut.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnSignOut.BackColor = Color.FromArgb(164, 213, 255);
			btnSignOut.FlatAppearance.BorderSize = 0;
			btnSignOut.FlatStyle = FlatStyle.Flat;
			btnSignOut.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			btnSignOut.ForeColor = Color.FromArgb(7, 57, 113);
			btnSignOut.Location = new Point(670, 21);
			btnSignOut.Name = "btnSignOut";
			btnSignOut.Size = new Size(106, 34);
			btnSignOut.TabIndex = 2;
			btnSignOut.Text = "Sign Out";
			btnSignOut.UseVisualStyleBackColor = false;
			btnSignOut.Click += btnSignOut_Click;
			// 
			// lblTitle
			// 
			lblTitle.AutoSize = true;
			lblTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
			lblTitle.ForeColor = Color.FromArgb(8, 39, 78);
			lblTitle.Location = new Point(340, 112);
			lblTitle.Name = "lblTitle";
			lblTitle.Size = new Size(186, 37);
			lblTitle.TabIndex = 2;
			lblTitle.Text = "DASHBOARD";
			// 
			// lblSubtitle
			// 
			lblSubtitle.AutoSize = true;
			lblSubtitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
			lblSubtitle.ForeColor = Color.FromArgb(8, 39, 78);
			lblSubtitle.Location = new Point(260, 151);
			lblSubtitle.Name = "lblSubtitle";
			lblSubtitle.Size = new Size(383, 28);
			lblSubtitle.TabIndex = 1;
			lblSubtitle.Text = "MAIN MENU - PLEASE SELECT AN OPTION";
			// 
			// pnlTitleRuleLeft
			// 
			pnlTitleRuleLeft.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleLeft.Location = new Point(40, 130);
			pnlTitleRuleLeft.Name = "pnlTitleRuleLeft";
			pnlTitleRuleLeft.Size = new Size(200, 2);
			pnlTitleRuleLeft.TabIndex = 6;
			// 
			// pnlTitleRuleRight
			// 
			pnlTitleRuleRight.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleRight.Location = new Point(560, 130);
			pnlTitleRuleRight.Name = "pnlTitleRuleRight";
			pnlTitleRuleRight.Size = new Size(200, 2);
			pnlTitleRuleRight.TabIndex = 7;
			// 
			// lblWelcome
			// 
			lblWelcome.AutoSize = true;
			lblWelcome.Font = new Font("Segoe UI", 15F);
			lblWelcome.ForeColor = Color.FromArgb(13, 79, 156);
			lblWelcome.Location = new Point(350, 176);
			lblWelcome.Name = "lblWelcome";
			lblWelcome.Size = new Size(64, 19);
			lblWelcome.TabIndex = 5;
			lblWelcome.Text = "Welcome";
			// 
			// pnlMain
			// 
			pnlMain.Controls.Add(pnlCashDeposit);
			pnlMain.Controls.Add(pnlCashWithdrawal);
			pnlMain.Controls.Add(pnlBudgeting);
			pnlMain.Location = new Point(40, 205);
			pnlMain.Name = "pnlMain";
			pnlMain.Size = new Size(720, 220);
			pnlMain.TabIndex = 0;
			// 
			// pnlCashDeposit
			// 
			pnlCashDeposit.BackColor = Color.White;
			pnlCashDeposit.BorderStyle = BorderStyle.FixedSingle;
			pnlCashDeposit.Controls.Add(lblAIndex);
			pnlCashDeposit.Controls.Add(lblCashDepositAssistance);
			pnlCashDeposit.Controls.Add(lblAName);
			pnlCashDeposit.Cursor = Cursors.Hand;
			pnlCashDeposit.Location = new Point(0, 0);
			pnlCashDeposit.Name = "pnlCashDeposit";
			pnlCashDeposit.Size = new Size(220, 200);
			pnlCashDeposit.TabIndex = 0;
			pnlCashDeposit.Click += btnCashDeposit_Click;
			pnlCashDeposit.Paint += pnlOptionA_Paint;
			// 
			// lblAIndex
			// 
			lblAIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblAIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblAIndex.ForeColor = Color.White;
			lblAIndex.Location = new Point(20, 73);
			lblAIndex.Name = "lblAIndex";
			lblAIndex.Size = new Size(56, 56);
			lblAIndex.TabIndex = 1;
			lblAIndex.Text = "A";
			lblAIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblAIndex.Click += btnCashDeposit_Click;
			// 
			// lblCashDepositAssistance
			// 
			lblCashDepositAssistance.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
			lblCashDepositAssistance.Location = new Point(20, 170);
			lblCashDepositAssistance.Name = "lblCashDepositAssistance";
			lblCashDepositAssistance.Size = new Size(180, 18);
			lblCashDepositAssistance.TabIndex = 3;
			lblCashDepositAssistance.Text = "(Ask for Assistance)";
			lblCashDepositAssistance.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// lblAName
			// 
			lblAName.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblAName.Location = new Point(83, 31);
			lblAName.Name = "lblAName";
			lblAName.Size = new Size(132, 139);
			lblAName.TabIndex = 2;
			lblAName.Text = "CASH\r\nDEPOSIT";
			lblAName.TextAlign = ContentAlignment.MiddleLeft;
			lblAName.Click += btnCashDeposit_Click;
			// 
			// pnlCashWithdrawal
			// 
			pnlCashWithdrawal.BackColor = Color.White;
			pnlCashWithdrawal.BorderStyle = BorderStyle.FixedSingle;
			pnlCashWithdrawal.Controls.Add(lblBIndex);
			pnlCashWithdrawal.Controls.Add(lblBName);
			pnlCashWithdrawal.Cursor = Cursors.Hand;
			pnlCashWithdrawal.Location = new Point(250, 0);
			pnlCashWithdrawal.Name = "pnlCashWithdrawal";
			pnlCashWithdrawal.Size = new Size(220, 200);
			pnlCashWithdrawal.TabIndex = 1;
			pnlCashWithdrawal.Click += btnCashWithdrawal_Click;
			// 
			// lblBIndex
			// 
			lblBIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblBIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblBIndex.ForeColor = Color.White;
			lblBIndex.Location = new Point(14, 73);
			lblBIndex.Name = "lblBIndex";
			lblBIndex.Size = new Size(56, 56);
			lblBIndex.TabIndex = 1;
			lblBIndex.Text = "B";
			lblBIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblBIndex.Click += btnCashWithdrawal_Click;
			// 
			// lblBName
			// 
			lblBName.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblBName.Location = new Point(76, 32);
			lblBName.Name = "lblBName";
			lblBName.Size = new Size(132, 142);
			lblBName.TabIndex = 2;
			lblBName.Text = "CASH\r\nWITHDRAWAL";
			lblBName.TextAlign = ContentAlignment.MiddleLeft;
			lblBName.Click += btnCashWithdrawal_Click;
			// 
			// pnlBudgeting
			// 
			pnlBudgeting.BackColor = Color.White;
			pnlBudgeting.BorderStyle = BorderStyle.FixedSingle;
			pnlBudgeting.Controls.Add(lblCIndex);
			pnlBudgeting.Controls.Add(lblCName);
			pnlBudgeting.Cursor = Cursors.Hand;
			pnlBudgeting.Location = new Point(500, 0);
			pnlBudgeting.Name = "pnlBudgeting";
			pnlBudgeting.Size = new Size(220, 200);
			pnlBudgeting.TabIndex = 2;
			pnlBudgeting.Click += btnBudgetingCounseling_Click;
			// 
			// lblCIndex
			// 
			lblCIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblCIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblCIndex.ForeColor = Color.White;
			lblCIndex.Location = new Point(14, 73);
			lblCIndex.Name = "lblCIndex";
			lblCIndex.Size = new Size(56, 56);
			lblCIndex.TabIndex = 1;
			lblCIndex.Text = "C";
			lblCIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblCIndex.Click += btnBudgetingCounseling_Click;
			// 
			// lblCName
			// 
			lblCName.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblCName.Location = new Point(83, 32);
			lblCName.Name = "lblCName";
			lblCName.Size = new Size(132, 142);
			lblCName.TabIndex = 2;
			lblCName.Text = "BUDGETING/\r\nCOUNSELING";
			lblCName.TextAlign = ContentAlignment.MiddleLeft;
			lblCName.Click += btnBudgetingCounseling_Click;
			// 
			// pnlFooter
			// 
			pnlFooter.BackColor = Color.FromArgb(8, 52, 105);
			pnlFooter.Controls.Add(lblSecurity);
			pnlFooter.Controls.Add(lblSecuritySubtitle);
			pnlFooter.Controls.Add(lblDateTime);
			pnlFooter.Dock = DockStyle.Bottom;
			pnlFooter.Location = new Point(0, 456);
			pnlFooter.Name = "pnlFooter";
			pnlFooter.Padding = new Padding(16, 8, 16, 8);
			pnlFooter.Size = new Size(800, 64);
			pnlFooter.TabIndex = 4;
			// 
			// lblSecurity
			// 
			lblSecurity.AutoSize = true;
			lblSecurity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblSecurity.ForeColor = Color.White;
			lblSecurity.Location = new Point(24, 9);
			lblSecurity.Name = "lblSecurity";
			lblSecurity.Size = new Size(98, 15);
			lblSecurity.TabIndex = 0;
			lblSecurity.Text = "SECURE SYSTEM";
			// 
			// lblSecuritySubtitle
			// 
			lblSecuritySubtitle.AutoSize = true;
			lblSecuritySubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblSecuritySubtitle.ForeColor = Color.White;
			lblSecuritySubtitle.Location = new Point(24, 23);
			lblSecuritySubtitle.Name = "lblSecuritySubtitle";
			lblSecuritySubtitle.Size = new Size(158, 15);
			lblSecuritySubtitle.TabIndex = 1;
			lblSecuritySubtitle.Text = "Your security is our priority.";
			// 
			// lblDateTime
			// 
			lblDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			lblDateTime.Font = new Font("Segoe UI", 10F);
			lblDateTime.ForeColor = Color.White;
			lblDateTime.Location = new Point(520, 8);
			lblDateTime.Name = "lblDateTime";
			lblDateTime.Size = new Size(264, 48);
			lblDateTime.TabIndex = 2;
			lblDateTime.TextAlign = ContentAlignment.MiddleRight;
			// 
			// clockTimer
			// 
			clockTimer.Interval = 1000;
			clockTimer.Tick += clockTimer_Tick;
			// 
			// DashboardForm
			// 
			AutoScaleDimensions = new SizeF(12F, 30F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 520);
			Controls.Add(pnlMain);
			Controls.Add(lblWelcome);
			Controls.Add(lblSubtitle);
			Controls.Add(lblTitle);
			Controls.Add(pnlTitleRuleLeft);
			Controls.Add(pnlTitleRuleRight);
			Controls.Add(pnlHeader);
			Controls.Add(pnlFooter);
			Font = new Font("Segoe UI", 16F);
			FormBorderStyle = FormBorderStyle.None;
			Name = "DashboardForm";
			Text = "Dashboard";
			WindowState = FormWindowState.Maximized;
			FormClosed += DashboardForm_FormClosed;
			Load += DashboardForm_Load;
			pnlHeader.ResumeLayout(false);
			pnlHeader.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pbSchoolIcon).EndInit();
			pnlMain.ResumeLayout(false);
			pnlCashDeposit.ResumeLayout(false);
			pnlCashWithdrawal.ResumeLayout(false);
			pnlBudgeting.ResumeLayout(false);
			pnlFooter.ResumeLayout(false);
			pnlFooter.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		private System.Windows.Forms.Panel pnlHeader;
		private System.Windows.Forms.PictureBox pbSchoolIcon;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblAppSubtitle;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblWelcome;
		private System.Windows.Forms.Panel pnlTitleRuleLeft;
		private System.Windows.Forms.Panel pnlTitleRuleRight;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlCashDeposit;
        private System.Windows.Forms.Label lblAIndex;
        private System.Windows.Forms.Label lblAName;
        private System.Windows.Forms.Label lblCashDepositAssistance;
        private System.Windows.Forms.Panel pnlCashWithdrawal;
        private System.Windows.Forms.Label lblBIndex;
        private System.Windows.Forms.Label lblBName;
        private System.Windows.Forms.Panel pnlBudgeting;
        private System.Windows.Forms.Label lblCIndex;
        private System.Windows.Forms.Label lblCName;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblSecurity;
        private System.Windows.Forms.Label lblSecuritySubtitle;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Timer clockTimer;
    }
}