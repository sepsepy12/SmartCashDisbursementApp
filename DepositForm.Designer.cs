using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
    partial class DepositForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
			if (disposing)
            {
				clockTimer?.Stop();
				components?.Dispose();
            }
            base.Dispose(disposing);
        }

		private void InitializeComponent()
		{
			components = new Container();
			pnlHeader = new Panel();
			pbSchoolIcon = new PictureBox();
			lblAppName = new Label();
			lblSubTitle = new Label();
			lblSectionTitle = new Label();
			pnlTitleRuleLeft = new Panel();
			pnlTitleRuleRight = new Panel();
			pnlContent = new Panel();
			label1 = new Label();
			pnlOptions = new Panel();
			pnlAuto = new Panel();
			lblAutoIndex = new Label();
			lblAutoTitle = new Label();
			lblAutoDesc = new Label();
			pnlSpecific = new Panel();
			lblSpecificIndex = new Label();
			lblSpecificTitle = new Label();
			lblSpecificDesc = new Label();
			pnlCategorySelection = new Panel();
			btnSavings = new Button();
			btnWants = new Button();
			btnNeeds = new Button();
			pnlSpecificReview = new Panel();
			lblSpecificReview = new Label();
			btnChangeCategory = new Button();
			lblChooseMethod = new Label();
			lblAmountHint = new Label();
			pnlAmountBox = new Panel();
			lblPeso = new Label();
			txtAmountDisplay = new TextBox();
			pnlFooter = new Panel();
			lblDateTime = new Label();
			lblFooter = new Label();
			pnlActionBar = new Panel();
			btnBack = new Button();
			btnClear = new Button();
			btnConfirm = new Button();
			clockTimer = new System.Windows.Forms.Timer(components);
			pnlHeader.SuspendLayout();
			((ISupportInitialize)pbSchoolIcon).BeginInit();
			pnlContent.SuspendLayout();
			pnlOptions.SuspendLayout();
			pnlAuto.SuspendLayout();
			pnlSpecific.SuspendLayout();
			pnlCategorySelection.SuspendLayout();
			pnlSpecificReview.SuspendLayout();
			pnlAmountBox.SuspendLayout();
			pnlFooter.SuspendLayout();
			pnlActionBar.SuspendLayout();
			SuspendLayout();
			// 
			// pnlHeader
			// 
			pnlHeader.BackColor = Color.FromArgb(7, 57, 113);
			pnlHeader.Controls.Add(pbSchoolIcon);
			pnlHeader.Controls.Add(lblAppName);
			pnlHeader.Controls.Add(lblSubTitle);
			pnlHeader.Dock = DockStyle.Top;
			pnlHeader.Location = new Point(0, 0);
			pnlHeader.Name = "pnlHeader";
			pnlHeader.Size = new Size(800, 76);
			pnlHeader.TabIndex = 6;
			// 
			// pbSchoolIcon
			// 
			pbSchoolIcon.Image = Properties.Resources.PLMUN_AND_CITCS_icon;
			pbSchoolIcon.Location = new Point(16, 11);
			pbSchoolIcon.Name = "pbSchoolIcon";
			pbSchoolIcon.Size = new Size(64, 54);
			pbSchoolIcon.SizeMode = PictureBoxSizeMode.Zoom;
			pbSchoolIcon.TabIndex = 7;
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
			// lblSubTitle
			// 
			lblSubTitle.AutoSize = true;
			lblSubTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			lblSubTitle.ForeColor = Color.FromArgb(164, 213, 255);
			lblSubTitle.Location = new Point(98, 42);
			lblSubTitle.Name = "lblSubTitle";
			lblSubTitle.Size = new Size(171, 20);
			lblSubTitle.TabIndex = 4;
			lblSubTitle.Text = "BUDGETING MACHINE";
			// 
			// lblSectionTitle
			// 
			lblSectionTitle.AutoSize = true;
			lblSectionTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
			lblSectionTitle.ForeColor = Color.FromArgb(8, 39, 78);
			lblSectionTitle.Location = new Point(330, 16);
			lblSectionTitle.Name = "lblSectionTitle";
			lblSectionTitle.Size = new Size(168, 30);
			lblSectionTitle.TabIndex = 5;
			lblSectionTitle.Text = "CASH DEPOSIT";
			// 
			// pnlTitleRuleLeft
			// 
			pnlTitleRuleLeft.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleLeft.Location = new Point(40, 35);
			pnlTitleRuleLeft.Name = "pnlTitleRuleLeft";
			pnlTitleRuleLeft.Size = new Size(200, 2);
			pnlTitleRuleLeft.TabIndex = 9;
			// 
			// pnlTitleRuleRight
			// 
			pnlTitleRuleRight.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleRight.Location = new Point(560, 35);
			pnlTitleRuleRight.Name = "pnlTitleRuleRight";
			pnlTitleRuleRight.Size = new Size(200, 2);
			pnlTitleRuleRight.TabIndex = 10;
			// 
			// pnlContent
			// 
			pnlContent.AutoScroll = true;
			pnlContent.BackColor = Color.WhiteSmoke;
			pnlContent.Controls.Add(label1);
			pnlContent.Controls.Add(pnlOptions);
			pnlContent.Controls.Add(pnlCategorySelection);
			pnlContent.Controls.Add(pnlSpecificReview);
			pnlContent.Controls.Add(lblChooseMethod);
			pnlContent.Controls.Add(lblAmountHint);
			pnlContent.Controls.Add(pnlAmountBox);
			pnlContent.Controls.Add(lblSectionTitle);
			pnlContent.Controls.Add(pnlTitleRuleLeft);
			pnlContent.Controls.Add(pnlTitleRuleRight);
			pnlContent.Dock = DockStyle.Fill;
			pnlContent.Location = new Point(0, 76);
			pnlContent.Name = "pnlContent";
			pnlContent.Size = new Size(800, 408);
			pnlContent.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.FromArgb(8, 39, 78);
			label1.Location = new Point(140, 52);
			label1.Name = "label1";
			label1.Size = new Size(313, 21);
			label1.TabIndex = 8;
			label1.Text = "1. How much would you like to deposit?";
			label1.Click += label1_Click;
			// 
			// pnlOptions
			// 
			pnlOptions.Controls.Add(pnlAuto);
			pnlOptions.Controls.Add(pnlSpecific);
			pnlOptions.Location = new Point(140, 194);
			pnlOptions.Name = "pnlOptions";
			pnlOptions.Size = new Size(520, 140);
			pnlOptions.TabIndex = 0;
			// 
			// pnlAuto
			// 
			pnlAuto.BorderStyle = BorderStyle.FixedSingle;
			pnlAuto.Controls.Add(lblAutoIndex);
			pnlAuto.Controls.Add(lblAutoTitle);
			pnlAuto.Controls.Add(lblAutoDesc);
			pnlAuto.Cursor = Cursors.Hand;
			pnlAuto.Location = new Point(0, 0);
			pnlAuto.Name = "pnlAuto";
			pnlAuto.Size = new Size(260, 140);
			pnlAuto.TabIndex = 0;
			pnlAuto.Click += button1_Click;
			// 
			// lblAutoIndex
			// 
			lblAutoIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblAutoIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblAutoIndex.ForeColor = Color.White;
			lblAutoIndex.Location = new Point(18, 38);
			lblAutoIndex.Name = "lblAutoIndex";
			lblAutoIndex.Size = new Size(64, 64);
			lblAutoIndex.TabIndex = 0;
			lblAutoIndex.Text = "A";
			lblAutoIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblAutoIndex.Click += button1_Click;
			// 
			// lblAutoTitle
			// 
			lblAutoTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblAutoTitle.Location = new Point(100, 25);
			lblAutoTitle.Name = "lblAutoTitle";
			lblAutoTitle.Size = new Size(145, 60);
			lblAutoTitle.TabIndex = 1;
			lblAutoTitle.Text = "AUTOMATED BUDGETING SYSTEM";
			lblAutoTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblAutoTitle.Click += button1_Click;
			// 
			// lblAutoDesc
			// 
			lblAutoDesc.Font = new Font("Segoe UI", 12F);
			lblAutoDesc.Location = new Point(100, 85);
			lblAutoDesc.Name = "lblAutoDesc";
			lblAutoDesc.Size = new Size(145, 45);
			lblAutoDesc.TabIndex = 2;
			lblAutoDesc.Text = "(Allocate to pre-set categories)";
			lblAutoDesc.TextAlign = ContentAlignment.MiddleLeft;
			lblAutoDesc.Click += button1_Click;
			// 
			// pnlSpecific
			// 
			pnlSpecific.BorderStyle = BorderStyle.FixedSingle;
			pnlSpecific.Controls.Add(lblSpecificIndex);
			pnlSpecific.Controls.Add(lblSpecificTitle);
			pnlSpecific.Controls.Add(lblSpecificDesc);
			pnlSpecific.Cursor = Cursors.Hand;
			pnlSpecific.Location = new Point(270, 0);
			pnlSpecific.Name = "pnlSpecific";
			pnlSpecific.Size = new Size(250, 140);
			pnlSpecific.TabIndex = 1;
			pnlSpecific.Click += button5_Click;
			// 
			// lblSpecificIndex
			// 
			lblSpecificIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblSpecificIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblSpecificIndex.ForeColor = Color.White;
			lblSpecificIndex.Location = new Point(18, 38);
			lblSpecificIndex.Name = "lblSpecificIndex";
			lblSpecificIndex.Size = new Size(64, 64);
			lblSpecificIndex.TabIndex = 0;
			lblSpecificIndex.Text = "B";
			lblSpecificIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblSpecificIndex.Click += button5_Click;
			// 
			// lblSpecificTitle
			// 
			lblSpecificTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblSpecificTitle.Location = new Point(100, 25);
			lblSpecificTitle.Name = "lblSpecificTitle";
			lblSpecificTitle.Size = new Size(140, 60);
			lblSpecificTitle.TabIndex = 1;
			lblSpecificTitle.Text = "SPECIFIC SECTION DEPOSIT";
			lblSpecificTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblSpecificTitle.Click += button5_Click;
			// 
			// lblSpecificDesc
			// 
			lblSpecificDesc.Font = new Font("Segoe UI", 12F);
			lblSpecificDesc.Location = new Point(100, 85);
			lblSpecificDesc.Name = "lblSpecificDesc";
			lblSpecificDesc.Size = new Size(140, 45);
			lblSpecificDesc.TabIndex = 2;
			lblSpecificDesc.Text = "(Select a specific budget category)";
			lblSpecificDesc.TextAlign = ContentAlignment.MiddleLeft;
			lblSpecificDesc.Click += button5_Click;
			// 
			// pnlCategorySelection
			// 
			pnlCategorySelection.Controls.Add(btnSavings);
			pnlCategorySelection.Controls.Add(btnWants);
			pnlCategorySelection.Controls.Add(btnNeeds);
			pnlCategorySelection.Location = new Point(140, 344);
			pnlCategorySelection.Name = "pnlCategorySelection";
			pnlCategorySelection.Size = new Size(520, 70);
			pnlCategorySelection.TabIndex = 9;
			pnlCategorySelection.Visible = false;
			// 
			// btnSavings
			// 
			btnSavings.BackColor = Color.WhiteSmoke;
			btnSavings.FlatStyle = FlatStyle.Flat;
			btnSavings.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			btnSavings.Location = new Point(354, 10);
			btnSavings.Name = "btnSavings";
			btnSavings.Size = new Size(165, 50);
			btnSavings.TabIndex = 2;
			btnSavings.Tag = "Savings";
			btnSavings.Text = "C - SAVINGS";
			btnSavings.UseVisualStyleBackColor = false;
			btnSavings.Click += CategoryButton_Click;
			// 
			// btnWants
			// 
			btnWants.BackColor = Color.WhiteSmoke;
			btnWants.FlatStyle = FlatStyle.Flat;
			btnWants.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			btnWants.Location = new Point(177, 10);
			btnWants.Name = "btnWants";
			btnWants.Size = new Size(165, 50);
			btnWants.TabIndex = 1;
			btnWants.Tag = "Wants";
			btnWants.Text = "B - WANTS";
			btnWants.UseVisualStyleBackColor = false;
			btnWants.Click += CategoryButton_Click;
			// 
			// btnNeeds
			// 
			btnNeeds.BackColor = Color.WhiteSmoke;
			btnNeeds.FlatStyle = FlatStyle.Flat;
			btnNeeds.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			btnNeeds.Location = new Point(0, 10);
			btnNeeds.Name = "btnNeeds";
			btnNeeds.Size = new Size(165, 50);
			btnNeeds.TabIndex = 0;
			btnNeeds.Tag = "Needs";
			btnNeeds.Text = "A - NEEDS";
			btnNeeds.UseVisualStyleBackColor = false;
			btnNeeds.Click += CategoryButton_Click;
			// 
			// pnlSpecificReview
			// 
			pnlSpecificReview.BackColor = Color.White;
			pnlSpecificReview.BorderStyle = BorderStyle.FixedSingle;
			pnlSpecificReview.Controls.Add(lblSpecificReview);
			pnlSpecificReview.Controls.Add(btnChangeCategory);
			pnlSpecificReview.Location = new Point(140, 344);
			pnlSpecificReview.Name = "pnlSpecificReview";
			pnlSpecificReview.Size = new Size(520, 70);
			pnlSpecificReview.TabIndex = 10;
			pnlSpecificReview.Visible = false;
			// 
			// lblSpecificReview
			// 
			lblSpecificReview.Dock = DockStyle.Top;
			lblSpecificReview.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			lblSpecificReview.ForeColor = Color.FromArgb(20, 42, 78);
			lblSpecificReview.Location = new Point(0, 0);
			lblSpecificReview.Name = "lblSpecificReview";
			lblSpecificReview.Size = new Size(518, 40);
			lblSpecificReview.TabIndex = 0;
			lblSpecificReview.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// btnChangeCategory
			// 
			btnChangeCategory.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			btnChangeCategory.BackColor = Color.FromArgb(105, 112, 120);
			btnChangeCategory.FlatAppearance.BorderSize = 0;
			btnChangeCategory.FlatStyle = FlatStyle.Flat;
			btnChangeCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			btnChangeCategory.ForeColor = Color.White;
			btnChangeCategory.Location = new Point(360, 40);
			btnChangeCategory.Name = "btnChangeCategory";
			btnChangeCategory.Size = new Size(150, 26);
			btnChangeCategory.TabIndex = 1;
			btnChangeCategory.Text = "CHANGE CATEGORY";
			btnChangeCategory.UseVisualStyleBackColor = false;
			btnChangeCategory.Click += btnChangeCategory_Click;
			// 
			// lblChooseMethod
			// 
			lblChooseMethod.AutoSize = true;
			lblChooseMethod.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
			lblChooseMethod.ForeColor = Color.FromArgb(8, 39, 78);
			lblChooseMethod.Location = new Point(140, 164);
			lblChooseMethod.Name = "lblChooseMethod";
			lblChooseMethod.Size = new Size(212, 21);
			lblChooseMethod.TabIndex = 1;
			lblChooseMethod.Text = "2. Choose deposit method:";
			// 
			// lblAmountHint
			// 
			lblAmountHint.AutoSize = true;
			lblAmountHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
			lblAmountHint.Location = new Point(330, 149);
			lblAmountHint.Name = "lblAmountHint";
			lblAmountHint.Size = new Size(192, 15);
			lblAmountHint.TabIndex = 2;
			lblAmountHint.Text = "(Enter amount via numeric keypad)";
			// 
			// pnlAmountBox
			// 
			pnlAmountBox.BackColor = Color.WhiteSmoke;
			pnlAmountBox.BorderStyle = BorderStyle.FixedSingle;
			pnlAmountBox.Controls.Add(lblPeso);
			pnlAmountBox.Controls.Add(txtAmountDisplay);
			pnlAmountBox.Location = new Point(140, 76);
			pnlAmountBox.Name = "pnlAmountBox";
			pnlAmountBox.Size = new Size(520, 70);
			pnlAmountBox.TabIndex = 3;
			pnlAmountBox.Paint += pnlAmountBox_Paint;
			// 
			// lblPeso
			// 
			lblPeso.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			lblPeso.Location = new Point(20, 12);
			lblPeso.Name = "lblPeso";
			lblPeso.Size = new Size(40, 40);
			lblPeso.TabIndex = 0;
			lblPeso.Text = "₱";
			lblPeso.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// txtAmountDisplay
			// 
			txtAmountDisplay.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			txtAmountDisplay.Location = new Point(70, 12);
			txtAmountDisplay.Name = "txtAmountDisplay";
			txtAmountDisplay.Size = new Size(430, 39);
			txtAmountDisplay.TabIndex = 1;
			txtAmountDisplay.Text = "0.00";
			txtAmountDisplay.TextAlign = HorizontalAlignment.Center;
			// 
			// pnlFooter
			// 
			pnlFooter.BackColor = Color.FromArgb(8, 52, 105);
			pnlFooter.Controls.Add(lblDateTime);
			pnlFooter.Controls.Add(lblFooter);
			pnlFooter.Controls.Add(pnlActionBar);
			pnlFooter.Dock = DockStyle.Bottom;
			pnlFooter.Location = new Point(0, 484);
			pnlFooter.Name = "pnlFooter";
			pnlFooter.Size = new Size(800, 116);
			pnlFooter.TabIndex = 7;
			// 
			// lblDateTime
			// 
			lblDateTime.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			lblDateTime.AutoSize = true;
			lblDateTime.Font = new Font("Segoe UI", 10F);
			lblDateTime.ForeColor = Color.White;
			lblDateTime.Location = new Point(1220, 75);
			lblDateTime.Name = "lblDateTime";
			lblDateTime.Size = new Size(0, 19);
			lblDateTime.TabIndex = 0;
			lblDateTime.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lblFooter
			// 
			lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblFooter.ForeColor = Color.White;
			lblFooter.Location = new Point(24, 60);
			lblFooter.Name = "lblFooter";
			lblFooter.Size = new Size(300, 44);
			lblFooter.TabIndex = 0;
			lblFooter.Text = "SECURE SYSTEM\r\nYour security is our priority.";
			lblFooter.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// pnlActionBar
			// 
			pnlActionBar.BackColor = Color.FromArgb(8, 52, 105);
			pnlActionBar.Controls.Add(btnBack);
			pnlActionBar.Controls.Add(btnClear);
			pnlActionBar.Controls.Add(btnConfirm);
			pnlActionBar.Dock = DockStyle.Top;
			pnlActionBar.Location = new Point(0, 0);
			pnlActionBar.Name = "pnlActionBar";
			pnlActionBar.Size = new Size(800, 52);
			pnlActionBar.TabIndex = 1;
			// 
			// btnBack
			// 
			btnBack.BackColor = Color.FromArgb(105, 112, 120);
			btnBack.Cursor = Cursors.Hand;
			btnBack.FlatAppearance.BorderSize = 0;
			btnBack.FlatStyle = FlatStyle.Flat;
			btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			btnBack.ForeColor = Color.White;
			btnBack.Location = new Point(24, 7);
			btnBack.Name = "btnBack";
			btnBack.Size = new Size(110, 38);
			btnBack.TabIndex = 1;
			btnBack.Text = "* BACK";
			btnBack.UseVisualStyleBackColor = false;
			btnBack.Click += button3_Click;
			// 
			// btnClear
			// 
			btnClear.BackColor = Color.FromArgb(190, 55, 55);
			btnClear.Cursor = Cursors.Hand;
			btnClear.FlatAppearance.BorderSize = 0;
			btnClear.FlatStyle = FlatStyle.Flat;
			btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			btnClear.ForeColor = Color.White;
			btnClear.Location = new Point(345, 7);
			btnClear.Name = "btnClear";
			btnClear.Size = new Size(110, 38);
			btnClear.TabIndex = 2;
			btnClear.Text = "D CLEAR";
			btnClear.UseVisualStyleBackColor = false;
			btnClear.Click += btnClear_Click;
			// 
			// btnConfirm
			// 
			btnConfirm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			btnConfirm.BackColor = Color.FromArgb(22, 132, 74);
			btnConfirm.Cursor = Cursors.Hand;
			btnConfirm.FlatAppearance.BorderSize = 0;
			btnConfirm.FlatStyle = FlatStyle.Flat;
			btnConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			btnConfirm.ForeColor = Color.White;
			btnConfirm.Location = new Point(1226, 7);
			btnConfirm.Name = "btnConfirm";
			btnConfirm.Size = new Size(150, 38);
			btnConfirm.TabIndex = 3;
			btnConfirm.Text = "# CONFIRM";
			btnConfirm.UseVisualStyleBackColor = false;
			btnConfirm.Click += button4_Click;
			// 
			// clockTimer
			// 
			clockTimer.Interval = 1000;
			clockTimer.Tick += clockTimer_Tick;
			// 
			// DepositForm
			// 
			AutoScaleDimensions = new SizeF(12F, 30F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 600);
			Controls.Add(pnlContent);
			Controls.Add(pnlHeader);
			Controls.Add(pnlFooter);
			Font = new Font("Segoe UI", 16F);
			FormBorderStyle = FormBorderStyle.None;
			Name = "DepositForm";
			Text = "Deposit";
			WindowState = FormWindowState.Maximized;
			FormClosed += DepositForm_FormClosed;
			Load += DepositForm_Load;
			pnlHeader.ResumeLayout(false);
			pnlHeader.PerformLayout();
			((ISupportInitialize)pbSchoolIcon).EndInit();
			pnlContent.ResumeLayout(false);
			pnlContent.PerformLayout();
			pnlOptions.ResumeLayout(false);
			pnlAuto.ResumeLayout(false);
			pnlSpecific.ResumeLayout(false);
			pnlCategorySelection.ResumeLayout(false);
			pnlSpecificReview.ResumeLayout(false);
			pnlAmountBox.ResumeLayout(false);
			pnlAmountBox.PerformLayout();
			pnlFooter.ResumeLayout(false);
			pnlFooter.PerformLayout();
			pnlActionBar.ResumeLayout(false);
			ResumeLayout(false);
		}

		private Panel pnlHeader;
		private PictureBox pbSchoolIcon;
        private Label lblAppName;
        private Label lblSectionTitle;
        private Label lblSubTitle;
		private Panel pnlTitleRuleLeft;
		private Panel pnlTitleRuleRight;
		private Panel pnlContent;
        private Panel pnlAmountBox;
        private Label lblPeso;
        private TextBox txtAmountDisplay;
        private Label lblAmountHint;
        private Label lblChooseMethod;
        private Panel pnlOptions;
        private Panel pnlAuto;
		private Label lblAutoIndex;
        private Label lblAutoTitle;
        private Label lblAutoDesc;
        private Panel pnlSpecific;
		private Label lblSpecificIndex;
        private Label lblSpecificTitle;
        private Label lblSpecificDesc;
		private Panel pnlCategorySelection;
		private Button btnNeeds;
		private Button btnWants;
		private Button btnSavings;
		private Panel pnlSpecificReview;
		private Label lblSpecificReview;
		private Button btnChangeCategory;
        private Panel pnlFooter;
		private Panel pnlActionBar;
        private Button btnBack;
        private Button btnClear;
        private Button btnConfirm;
        private Label lblFooter;
		private Label lblDateTime;
		private System.Windows.Forms.Timer clockTimer;
        private Label label1;
    }
}
