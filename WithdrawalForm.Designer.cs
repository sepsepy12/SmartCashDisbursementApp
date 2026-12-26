using System.Drawing;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	partial class WithdrawalForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
				components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			pnlHeader = new Panel();
			pbSchoolIcon = new PictureBox();
			lblAppSubtitle = new Label();
			lblAppName = new Label();
			label1 = new Label();
			pnlTitleRuleLeft = new Panel();
			pnlTitleRuleRight = new Panel();
			label2 = new Label();
			label3 = new Label();
			label4 = new Label();
			lblAvailableBalance = new Label();
			lblAvailableBalanceValue = new Label();
			lblReview = new Label();
			pnlAmount = new Panel();
			txtAmount = new TextBox();
			lblPeso = new Label();
			lblAmountHint = new Label();
			pnlNeedsCard = new Panel();
			lblNeedsIndex = new Label();
			lblNeedsTitle = new Label();
			lblNeedsDescription = new Label();
			pnlWantsCard = new Panel();
			lblWantsIndex = new Label();
			lblWantsTitle = new Label();
			lblWantsDescription = new Label();
			pnlSavingsCard = new Panel();
			lblSavingsIndex = new Label();
			lblSavingsTitle = new Label();
			lblSavingsDescription = new Label();
			pnlFooter = new Panel();
			pnlSecurityFooter = new Panel();
			dateTimeLabel = new Label();
			lblFooterSubtitle = new Label();
			lblFooter = new Label();
			actionBar = new Panel();
			btnBack = new Button();
			btnClear = new Button();
			btnConfirm = new Button();
			pnlHeader.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pbSchoolIcon).BeginInit();
			pnlAmount.SuspendLayout();
			pnlNeedsCard.SuspendLayout();
			pnlWantsCard.SuspendLayout();
			pnlSavingsCard.SuspendLayout();
			pnlFooter.SuspendLayout();
			pnlSecurityFooter.SuspendLayout();
			actionBar.SuspendLayout();
			SuspendLayout();
			// 
			// pnlHeader
			// 
			pnlHeader.BackColor = Color.FromArgb(7, 57, 113);
			pnlHeader.Controls.Add(pbSchoolIcon);
			pnlHeader.Controls.Add(lblAppSubtitle);
			pnlHeader.Controls.Add(lblAppName);
			pnlHeader.Dock = DockStyle.Top;
			pnlHeader.Location = new Point(0, 0);
			pnlHeader.Name = "pnlHeader";
			pnlHeader.Size = new Size(800, 76);
			pnlHeader.TabIndex = 12;
			// 
			// pbSchoolIcon
			// 
			pbSchoolIcon.Image = Properties.Resources.PLMUN_AND_CITCS_icon;
			pbSchoolIcon.Location = new Point(16, 11);
			pbSchoolIcon.Name = "pbSchoolIcon";
			pbSchoolIcon.Size = new Size(64, 54);
			pbSchoolIcon.SizeMode = PictureBoxSizeMode.Zoom;
			pbSchoolIcon.TabIndex = 2;
			pbSchoolIcon.TabStop = false;
			// 
			// lblAppSubtitle
			// 
			lblAppSubtitle.AutoSize = true;
			lblAppSubtitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			lblAppSubtitle.ForeColor = Color.FromArgb(164, 213, 255);
			lblAppSubtitle.Location = new Point(98, 42);
			lblAppSubtitle.Name = "lblAppSubtitle";
			lblAppSubtitle.Size = new Size(171, 20);
			lblAppSubtitle.TabIndex = 0;
			lblAppSubtitle.Text = "BUDGETING MACHINE";
			// 
			// lblAppName
			// 
			lblAppName.AutoSize = true;
			lblAppName.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
			lblAppName.ForeColor = Color.White;
			lblAppName.Location = new Point(96, 13);
			lblAppName.Name = "lblAppName";
			lblAppName.Size = new Size(340, 31);
			lblAppName.TabIndex = 1;
			lblAppName.Text = "SMART CASH DISBURSEMENT";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
			label1.ForeColor = Color.FromArgb(8, 39, 78);
			label1.Location = new Point(315, 104);
			label1.Name = "label1";
			label1.Size = new Size(220, 30);
			label1.TabIndex = 11;
			label1.Text = "CASH WITHDRAWAL";
			label1.Click += label1_Click;
			// 
			// pnlTitleRuleLeft
			// 
			pnlTitleRuleLeft.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleLeft.Location = new Point(40, 120);
			pnlTitleRuleLeft.Name = "pnlTitleRuleLeft";
			pnlTitleRuleLeft.Size = new Size(200, 2);
			pnlTitleRuleLeft.TabIndex = 12;
			// 
			// pnlTitleRuleRight
			// 
			pnlTitleRuleRight.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleRight.Location = new Point(560, 120);
			pnlTitleRuleRight.Name = "pnlTitleRuleRight";
			pnlTitleRuleRight.Size = new Size(200, 2);
			pnlTitleRuleRight.TabIndex = 13;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
			label2.ForeColor = Color.FromArgb(8, 39, 78);
			label2.Location = new Point(300, 132);
			label2.Name = "label2";
			label2.Size = new Size(184, 21);
			label2.TabIndex = 10;
			label2.Text = "WITHDRAWAL DETAILS";
			label2.Click += label2_Click;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
			label3.ForeColor = Color.FromArgb(8, 39, 78);
			label3.Location = new Point(235, 164);
			label3.Name = "label3";
			label3.Size = new Size(383, 21);
			label3.TabIndex = 9;
			label3.Text = "1. HOW MUCH WOULD YOU LIKE TO WITHDRAW?";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
			label4.ForeColor = Color.FromArgb(8, 39, 78);
			label4.Location = new Point(24, 274);
			label4.Name = "label4";
			label4.Size = new Size(322, 21);
			label4.TabIndex = 8;
			label4.Text = "2. CHOOSE WHERE TO WITHDRAW FROM:";
			label4.Click += label4_Click;
			// 
			// lblAvailableBalance
			// 
			lblAvailableBalance.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
			lblAvailableBalance.ForeColor = Color.FromArgb(60, 75, 90);
			lblAvailableBalance.Location = new Point(466, 274);
			lblAvailableBalance.Name = "lblAvailableBalance";
			lblAvailableBalance.Size = new Size(310, 22);
			lblAvailableBalance.TabIndex = 5;
			lblAvailableBalance.Text = "Available balance: ₱0.00";
			lblAvailableBalance.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lblAvailableBalanceValue
			// 
			lblAvailableBalanceValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblAvailableBalanceValue.ForeColor = Color.FromArgb(25, 45, 70);
			lblAvailableBalanceValue.Location = new Point(606, 274);
			lblAvailableBalanceValue.Name = "lblAvailableBalanceValue";
			lblAvailableBalanceValue.Size = new Size(170, 22);
			lblAvailableBalanceValue.TabIndex = 14;
			lblAvailableBalanceValue.Text = "select a category";
			lblAvailableBalanceValue.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lblReview
			// 
			lblReview.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblReview.ForeColor = Color.FromArgb(45, 65, 85);
			lblReview.Location = new Point(24, 408);
			lblReview.Name = "lblReview";
			lblReview.Size = new Size(752, 44);
			lblReview.TabIndex = 4;
			lblReview.Text = "Enter an amount and select a category to continue.";
			lblReview.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// pnlAmount
			// 
			pnlAmount.BackColor = Color.WhiteSmoke;
			pnlAmount.BorderStyle = BorderStyle.FixedSingle;
			pnlAmount.Controls.Add(txtAmount);
			pnlAmount.Controls.Add(lblPeso);
			pnlAmount.Location = new Point(130, 196);
			pnlAmount.Name = "pnlAmount";
			pnlAmount.Size = new Size(540, 52);
			pnlAmount.TabIndex = 7;
			// 
			// txtAmount
			// 
			txtAmount.BorderStyle = BorderStyle.None;
			txtAmount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			txtAmount.ForeColor = Color.DimGray;
			txtAmount.Location = new Point(170, 6);
			txtAmount.Name = "txtAmount";
			txtAmount.Size = new Size(220, 32);
			txtAmount.TabIndex = 0;
			txtAmount.Text = "0.00";
			txtAmount.TextAlign = HorizontalAlignment.Center;
			// 
			// lblPeso
			// 
			lblPeso.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			lblPeso.ForeColor = Color.DimGray;
			lblPeso.Location = new Point(130, 5);
			lblPeso.Name = "lblPeso";
			lblPeso.Size = new Size(40, 40);
			lblPeso.TabIndex = 1;
			lblPeso.Text = "₱";
			lblPeso.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// lblAmountHint
			// 
			lblAmountHint.AutoSize = true;
			lblAmountHint.Font = new Font("Segoe UI", 9F);
			lblAmountHint.Location = new Point(280, 251);
			lblAmountHint.Name = "lblAmountHint";
			lblAmountHint.Size = new Size(193, 15);
			lblAmountHint.TabIndex = 6;
			lblAmountHint.Text = "(Enter amount via numeric keypad)";
			// 
			// pnlNeedsCard
			// 
			pnlNeedsCard.BackColor = Color.White;
			pnlNeedsCard.BorderStyle = BorderStyle.FixedSingle;
			pnlNeedsCard.Controls.Add(lblNeedsIndex);
			pnlNeedsCard.Controls.Add(lblNeedsTitle);
			pnlNeedsCard.Controls.Add(lblNeedsDescription);
			pnlNeedsCard.Cursor = Cursors.Hand;
			pnlNeedsCard.Location = new Point(0, 0);
			pnlNeedsCard.Name = "pnlNeedsCard";
			pnlNeedsCard.Size = new Size(200, 100);
			pnlNeedsCard.TabIndex = 3;
			pnlNeedsCard.Click += button1_Click;
			// 
			// lblNeedsIndex
			// 
			lblNeedsIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblNeedsIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblNeedsIndex.ForeColor = Color.White;
			lblNeedsIndex.Location = new Point(0, 0);
			lblNeedsIndex.Name = "lblNeedsIndex";
			lblNeedsIndex.Size = new Size(56, 56);
			lblNeedsIndex.TabIndex = 0;
			lblNeedsIndex.Text = "A";
			lblNeedsIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblNeedsIndex.Click += button1_Click;
			// 
			// lblNeedsTitle
			// 
			lblNeedsTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblNeedsTitle.Location = new Point(0, 0);
			lblNeedsTitle.Name = "lblNeedsTitle";
			lblNeedsTitle.Size = new Size(100, 23);
			lblNeedsTitle.TabIndex = 1;
			lblNeedsTitle.Text = "NEEDS";
			lblNeedsTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblNeedsTitle.Click += button1_Click;
			// 
			// lblNeedsDescription
			// 
			lblNeedsDescription.Font = new Font("Segoe UI", 12F);
			lblNeedsDescription.Location = new Point(0, 0);
			lblNeedsDescription.Name = "lblNeedsDescription";
			lblNeedsDescription.Size = new Size(100, 23);
			lblNeedsDescription.TabIndex = 2;
			lblNeedsDescription.Text = "WITHDRAWAL FOR ESSENTIAL LIVING EXPENSES";
			lblNeedsDescription.TextAlign = ContentAlignment.MiddleLeft;
			lblNeedsDescription.Click += button1_Click;
			// 
			// pnlWantsCard
			// 
			pnlWantsCard.BackColor = Color.White;
			pnlWantsCard.BorderStyle = BorderStyle.FixedSingle;
			pnlWantsCard.Controls.Add(lblWantsIndex);
			pnlWantsCard.Controls.Add(lblWantsTitle);
			pnlWantsCard.Controls.Add(lblWantsDescription);
			pnlWantsCard.Cursor = Cursors.Hand;
			pnlWantsCard.Location = new Point(0, 0);
			pnlWantsCard.Name = "pnlWantsCard";
			pnlWantsCard.Size = new Size(200, 100);
			pnlWantsCard.TabIndex = 2;
			pnlWantsCard.Click += button2_Click;
			// 
			// lblWantsIndex
			// 
			lblWantsIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblWantsIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblWantsIndex.ForeColor = Color.White;
			lblWantsIndex.Location = new Point(0, 0);
			lblWantsIndex.Name = "lblWantsIndex";
			lblWantsIndex.Size = new Size(56, 56);
			lblWantsIndex.TabIndex = 0;
			lblWantsIndex.Text = "B";
			lblWantsIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblWantsIndex.Click += button2_Click;
			// 
			// lblWantsTitle
			// 
			lblWantsTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblWantsTitle.Location = new Point(0, 0);
			lblWantsTitle.Name = "lblWantsTitle";
			lblWantsTitle.Size = new Size(100, 23);
			lblWantsTitle.TabIndex = 1;
			lblWantsTitle.Text = "WANTS";
			lblWantsTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblWantsTitle.Click += button2_Click;
			// 
			// lblWantsDescription
			// 
			lblWantsDescription.Font = new Font("Segoe UI", 12F);
			lblWantsDescription.Location = new Point(0, 0);
			lblWantsDescription.Name = "lblWantsDescription";
			lblWantsDescription.Size = new Size(100, 23);
			lblWantsDescription.TabIndex = 2;
			lblWantsDescription.Text = "WITHDRAWAL FOR DISCRETIONARY OR LEISURE SPENDING";
			lblWantsDescription.TextAlign = ContentAlignment.MiddleLeft;
			lblWantsDescription.Click += button2_Click;
			// 
			// pnlSavingsCard
			// 
			pnlSavingsCard.BackColor = Color.White;
			pnlSavingsCard.BorderStyle = BorderStyle.FixedSingle;
			pnlSavingsCard.Controls.Add(lblSavingsIndex);
			pnlSavingsCard.Controls.Add(lblSavingsTitle);
			pnlSavingsCard.Controls.Add(lblSavingsDescription);
			pnlSavingsCard.Cursor = Cursors.Hand;
			pnlSavingsCard.Location = new Point(0, 0);
			pnlSavingsCard.Name = "pnlSavingsCard";
			pnlSavingsCard.Size = new Size(200, 100);
			pnlSavingsCard.TabIndex = 1;
			pnlSavingsCard.Click += button3_Click;
			// 
			// lblSavingsIndex
			// 
			lblSavingsIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblSavingsIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblSavingsIndex.ForeColor = Color.White;
			lblSavingsIndex.Location = new Point(0, 0);
			lblSavingsIndex.Name = "lblSavingsIndex";
			lblSavingsIndex.Size = new Size(56, 56);
			lblSavingsIndex.TabIndex = 0;
			lblSavingsIndex.Text = "C";
			lblSavingsIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblSavingsIndex.Click += button3_Click;
			// 
			// lblSavingsTitle
			// 
			lblSavingsTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblSavingsTitle.Location = new Point(0, 0);
			lblSavingsTitle.Name = "lblSavingsTitle";
			lblSavingsTitle.Size = new Size(100, 23);
			lblSavingsTitle.TabIndex = 1;
			lblSavingsTitle.Text = "SAVINGS";
			lblSavingsTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblSavingsTitle.Click += button3_Click;
			// 
			// lblSavingsDescription
			// 
			lblSavingsDescription.Font = new Font("Segoe UI", 12F);
			lblSavingsDescription.Location = new Point(0, 0);
			lblSavingsDescription.Name = "lblSavingsDescription";
			lblSavingsDescription.Size = new Size(100, 23);
			lblSavingsDescription.TabIndex = 2;
			lblSavingsDescription.Text = "WITHDRAWAL FROM EMERGENCY OR GOAL FUNDS";
			lblSavingsDescription.TextAlign = ContentAlignment.MiddleLeft;
			lblSavingsDescription.Click += button3_Click;
			// 
			// pnlFooter
			// 
			pnlFooter.BackColor = Color.FromArgb(8, 52, 105);
			pnlFooter.Controls.Add(pnlSecurityFooter);
			pnlFooter.Controls.Add(actionBar);
			pnlFooter.Dock = DockStyle.Bottom;
			pnlFooter.Location = new Point(0, 404);
			pnlFooter.Name = "pnlFooter";
			pnlFooter.Size = new Size(800, 116);
			pnlFooter.TabIndex = 0;
			// 
			// pnlSecurityFooter
			// 
			pnlSecurityFooter.BackColor = Color.FromArgb(8, 52, 105);
			pnlSecurityFooter.Controls.Add(dateTimeLabel);
			pnlSecurityFooter.Controls.Add(lblFooterSubtitle);
			pnlSecurityFooter.Controls.Add(lblFooter);
			pnlSecurityFooter.Dock = DockStyle.Bottom;
			pnlSecurityFooter.Location = new Point(0, 52);
			pnlSecurityFooter.Name = "pnlSecurityFooter";
			pnlSecurityFooter.Size = new Size(800, 64);
			pnlSecurityFooter.TabIndex = 0;
			// 
			// dateTimeLabel
			// 
			dateTimeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			dateTimeLabel.Font = new Font("Segoe UI", 10F);
			dateTimeLabel.ForeColor = Color.White;
			dateTimeLabel.Location = new Point(1136, 20);
			dateTimeLabel.Name = "dateTimeLabel";
			dateTimeLabel.Size = new Size(240, 24);
			dateTimeLabel.TabIndex = 0;
			dateTimeLabel.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lblFooterSubtitle
			// 
			lblFooterSubtitle.AutoSize = true;
			lblFooterSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblFooterSubtitle.ForeColor = Color.White;
			lblFooterSubtitle.Location = new Point(24, 31);
			lblFooterSubtitle.Name = "lblFooterSubtitle";
			lblFooterSubtitle.Size = new Size(158, 15);
			lblFooterSubtitle.TabIndex = 1;
			lblFooterSubtitle.Text = "Your security is our priority.";
			// 
			// lblFooter
			// 
			lblFooter.AutoSize = true;
			lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblFooter.ForeColor = Color.White;
			lblFooter.Location = new Point(25, 14);
			lblFooter.Name = "lblFooter";
			lblFooter.Size = new Size(98, 15);
			lblFooter.TabIndex = 2;
			lblFooter.Text = "SECURE SYSTEM";
			// 
			// actionBar
			// 
			actionBar.BackColor = Color.FromArgb(8, 52, 105);
			actionBar.Controls.Add(btnConfirm);
			actionBar.Controls.Add(btnClear);
			actionBar.Controls.Add(btnBack);
			actionBar.Dock = DockStyle.Top;
			actionBar.Location = new Point(0, 0);
			actionBar.Name = "actionBar";
			actionBar.Size = new Size(800, 52);
			actionBar.TabIndex = 1;
			// 
			// btnBack
			// 
			btnBack.BackColor = Color.FromArgb(90, 100, 115);
			btnBack.Cursor = Cursors.Hand;
			btnBack.FlatAppearance.BorderSize = 0;
			btnBack.FlatStyle = FlatStyle.Flat;
			btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			btnBack.ForeColor = Color.White;
			btnBack.Location = new Point(24, 7);
			btnBack.Name = "btnBack";
			btnBack.Size = new Size(110, 38);
			btnBack.TabIndex = 0;
			btnBack.Text = "* BACK";
			btnBack.UseVisualStyleBackColor = false;
			btnBack.Click += btnBack_Click;
			// 
			// btnClear
			// 
			btnClear.BackColor = Color.FromArgb(8, 80, 145);
			btnClear.Cursor = Cursors.Hand;
			btnClear.FlatAppearance.BorderSize = 0;
			btnClear.FlatStyle = FlatStyle.Flat;
			btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			btnClear.ForeColor = Color.White;
			btnClear.Location = new Point(345, 7);
			btnClear.Name = "btnClear";
			btnClear.Size = new Size(110, 38);
			btnClear.TabIndex = 1;
			btnClear.Text = "D CLEAR";
			btnClear.UseVisualStyleBackColor = false;
			btnClear.Click += btnClear_Click;
			// 
			// btnConfirm
			// 
			btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnConfirm.BackColor = Color.FromArgb(10, 125, 55);
			btnConfirm.Cursor = Cursors.Hand;
			btnConfirm.FlatAppearance.BorderSize = 0;
			btnConfirm.FlatStyle = FlatStyle.Flat;
			btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			btnConfirm.ForeColor = Color.White;
			btnConfirm.Location = new Point(626, 7);
			btnConfirm.Name = "btnConfirm";
			btnConfirm.Size = new Size(150, 38);
			btnConfirm.TabIndex = 2;
			btnConfirm.Text = "# CONFIRM";
			btnConfirm.UseVisualStyleBackColor = false;
			btnConfirm.Click += btnConfirm_Click;
			// 
			// WithdrawalForm
			// 
			AutoScaleDimensions = new SizeF(7F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(248, 249, 251);
			ClientSize = new Size(800, 520);
			Controls.Add(pnlFooter);
			Controls.Add(lblReview);
			Controls.Add(lblAvailableBalance);
			Controls.Add(lblAvailableBalanceValue);
			Controls.Add(lblAmountHint);
			Controls.Add(pnlAmount);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(pnlTitleRuleLeft);
			Controls.Add(pnlTitleRuleRight);
			Controls.Add(pnlHeader);
			Controls.Add(pnlSavingsCard);
			Controls.Add(pnlWantsCard);
			Controls.Add(pnlNeedsCard);
			Font = new Font("Segoe UI", 10F);
			FormBorderStyle = FormBorderStyle.None;
			Name = "WithdrawalForm";
			Text = "Cash Withdrawal";
			WindowState = FormWindowState.Maximized;
			pnlHeader.ResumeLayout(false);
			pnlHeader.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pbSchoolIcon).EndInit();
			pnlAmount.ResumeLayout(false);
			pnlAmount.PerformLayout();
			pnlNeedsCard.ResumeLayout(false);
			pnlWantsCard.ResumeLayout(false);
			pnlSavingsCard.ResumeLayout(false);
			pnlFooter.ResumeLayout(false);
			pnlSecurityFooter.ResumeLayout(false);
			pnlSecurityFooter.PerformLayout();
			actionBar.ResumeLayout(false);
			ResumeLayout(false);
			PerformLayout();
		}

		private Panel pnlHeader;
		private PictureBox pbSchoolIcon;
		private Label lblAppName;
		private Label lblAppSubtitle;
		private Label label1;
		private Panel pnlTitleRuleLeft;
		private Panel pnlTitleRuleRight;
		private Label label2;
		private Label label3;
		private Label label4;
		private Label lblAvailableBalance;
		private Label lblAvailableBalanceValue;
		private Label lblReview;
		private Panel pnlAmount;
		private Label lblPeso;
		private TextBox txtAmount;
		private Label lblAmountHint;
		private Panel pnlNeedsCard;
		private Label lblNeedsIndex;
		private Label lblNeedsTitle;
		private Label lblNeedsDescription;
		private Panel pnlWantsCard;
		private Label lblWantsIndex;
		private Label lblWantsTitle;
		private Label lblWantsDescription;
		private Panel pnlSavingsCard;
		private Label lblSavingsIndex;
		private Label lblSavingsTitle;
		private Label lblSavingsDescription;
		private Panel pnlFooter;
		private Panel pnlSecurityFooter;
		private Panel actionBar;
		private Label lblFooter;
		private Label lblFooterSubtitle;
		private Label dateTimeLabel;
		private Button btnBack;
		private Button btnClear;
		private Button btnConfirm;
	}
}
