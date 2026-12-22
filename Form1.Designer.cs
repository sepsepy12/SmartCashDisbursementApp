namespace SmartCashDisbursementApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			pnlHeader = new Panel();
			pbSchoolIcon = new PictureBox();
			lblAppName = new Label();
			lblAppSubtitle = new Label();
			pnlMain = new Panel();
			pnlContent = new Panel();
			lblTitle = new Label();
			pnlTitleRuleLeft = new Panel();
			pnlTitleRuleRight = new Panel();
			pnlRfidCard = new Panel();
			lblRfidStep = new Label();
			pnlRfidIllustration = new Panel();
			lblRfidHeading = new Label();
			lblRfidInstruction = new Label();
			lblRfidInput = new Label();
			txtRfidUid = new TextBox();
			lblRfidStatus = new Label();
			pnlPinCard = new Panel();
			lblPinStep = new Label();
			lblPinHeading = new Label();
			lblPinInstruction = new Label();
			lblPinIndicator1 = new Label();
			lblPinIndicator2 = new Label();
			lblPinIndicator3 = new Label();
			lblPinIndicator4 = new Label();
			txtPin = new TextBox();
			btnLogin = CreateKeypadButton("ENTER", "ENTER", new Point(270, 353), new Size(110, 38), true);
			pnlFooter = new Panel();
			lblSecurity = new Label();
			lblSecuritySubtitle = new Label();
			lblDateTime = new Label();
			clockTimer = new System.Windows.Forms.Timer(components);
			pnlHeader.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)pbSchoolIcon).BeginInit();
			pnlMain.SuspendLayout();
			pnlContent.SuspendLayout();
			pnlRfidCard.SuspendLayout();
			pnlPinCard.SuspendLayout();
			pnlFooter.SuspendLayout();
			SuspendLayout();
			// 
			// pnlHeader
			// 
			pnlHeader.BackColor = Color.FromArgb(7, 57, 113);
			pnlHeader.Controls.Add(pbSchoolIcon);
			pnlHeader.Controls.Add(lblAppName);
			pnlHeader.Controls.Add(lblAppSubtitle);
			pnlHeader.Dock = DockStyle.Top;
			pnlHeader.Location = new Point(0, 0);
			pnlHeader.Name = "pnlHeader";
			pnlHeader.Size = new Size(1100, 76);
			pnlHeader.TabIndex = 0;
			// 
			// pbSchoolIcon
			// 
			pbSchoolIcon.Image = Properties.Resources.PLMUN_AND_CITCS_icon;
			pbSchoolIcon.Location = new Point(16, 11);
			pbSchoolIcon.Name = "pbSchoolIcon";
			pbSchoolIcon.Size = new Size(64, 54);
			pbSchoolIcon.SizeMode = PictureBoxSizeMode.Zoom;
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
			lblAppSubtitle.Text = "BUDGETING MACHINE";
			// 
			// pnlMain
			// 
			pnlMain.BackColor = Color.FromArgb(248, 249, 251);
			pnlMain.Controls.Add(pnlContent);
			pnlMain.Dock = DockStyle.Fill;
			pnlMain.Name = "pnlMain";
			pnlMain.Resize += pnlMain_Resize;
			// 
			// pnlContent
			// 
			pnlContent.BackColor = Color.Transparent;
			pnlContent.Controls.Add(pnlTitleRuleLeft);
			pnlContent.Controls.Add(pnlTitleRuleRight);
			pnlContent.Controls.Add(lblTitle);
			pnlContent.Controls.Add(pnlRfidCard);
			pnlContent.Controls.Add(pnlPinCard);
			pnlContent.Location = new Point(108, 29);
			pnlContent.Name = "pnlContent";
			pnlContent.Size = new Size(884, 530);
			// 
			// lblTitle
			// 
			lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
			lblTitle.ForeColor = Color.FromArgb(8, 39, 78);
			lblTitle.Location = new Point(323, 9);
			lblTitle.Name = "lblTitle";
			lblTitle.Size = new Size(238, 52);
			lblTitle.Text = "LOGIN";
			lblTitle.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// title rules
			// 
			pnlTitleRuleLeft.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleLeft.Location = new Point(28, 34);
			pnlTitleRuleLeft.Name = "pnlTitleRuleLeft";
			pnlTitleRuleLeft.Size = new Size(260, 2);
			pnlTitleRuleRight.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleRight.Location = new Point(596, 34);
			pnlTitleRuleRight.Name = "pnlTitleRuleRight";
			pnlTitleRuleRight.Size = new Size(260, 2);
			// 
			// pnlRfidCard
			// 
			pnlRfidCard.BackColor = Color.White;
			pnlRfidCard.BorderStyle = BorderStyle.FixedSingle;
			pnlRfidCard.Controls.Add(lblRfidStep);
			pnlRfidCard.Controls.Add(pnlRfidIllustration);
			pnlRfidCard.Controls.Add(lblRfidHeading);
			pnlRfidCard.Controls.Add(lblRfidInstruction);
			pnlRfidCard.Controls.Add(lblRfidInput);
			pnlRfidCard.Controls.Add(txtRfidUid);
			pnlRfidCard.Controls.Add(lblRfidStatus);
			pnlRfidCard.Location = new Point(6, 74);
			pnlRfidCard.Name = "pnlRfidCard";
			pnlRfidCard.Size = new Size(420, 440);
			// 
			// lblRfidStep
			// 
			lblRfidStep.BackColor = Color.FromArgb(8, 80, 145);
			lblRfidStep.Dock = DockStyle.Top;
			lblRfidStep.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			lblRfidStep.ForeColor = Color.White;
			lblRfidStep.Height = 40;
			lblRfidStep.Name = "lblRfidStep";
			lblRfidStep.Text = "STEP 1";
			lblRfidStep.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// pnlRfidIllustration
			// 
			pnlRfidIllustration.BackColor = Color.FromArgb(239, 244, 249);
			pnlRfidIllustration.Location = new Point(135, 60);
			pnlRfidIllustration.Name = "pnlRfidIllustration";
			pnlRfidIllustration.Size = new Size(150, 125);
			pnlRfidIllustration.Paint += pnlRfidIllustration_Paint;
			// 
			// lblRfidHeading
			// 
			lblRfidHeading.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
			lblRfidHeading.ForeColor = Color.FromArgb(8, 39, 78);
			lblRfidHeading.Location = new Point(15, 192);
			lblRfidHeading.Name = "lblRfidHeading";
			lblRfidHeading.Size = new Size(388, 34);
			lblRfidHeading.Text = "TAP RFID CARD";
			lblRfidHeading.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// lblRfidInstruction
			// 
			lblRfidInstruction.Font = new Font("Segoe UI", 10F);
			lblRfidInstruction.ForeColor = Color.FromArgb(90, 100, 115);
			lblRfidInstruction.Location = new Point(20, 228);
			lblRfidInstruction.Name = "lblRfidInstruction";
			lblRfidInstruction.Size = new Size(378, 38);
			lblRfidInstruction.Text = "Please tap your registered RFID card to continue.";
			lblRfidInstruction.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// lblRfidInput
			// 
			lblRfidInput.AutoSize = true;
			lblRfidInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblRfidInput.ForeColor = Color.FromArgb(8, 39, 78);
			lblRfidInput.Location = new Point(25, 278);
			lblRfidInput.Name = "lblRfidInput";
			lblRfidInput.Text = "RFID UID";
			// 
			// txtRfidUid
			// 
			txtRfidUid.Font = new Font("Segoe UI", 11F);
			txtRfidUid.Location = new Point(25, 300);
			txtRfidUid.MaxLength = 50;
			txtRfidUid.Name = "txtRfidUid";
			txtRfidUid.PlaceholderText = "Scan RFID card or enter UID";
			txtRfidUid.Size = new Size(368, 27);
			txtRfidUid.TabIndex = 0;
			txtRfidUid.TextAlign = HorizontalAlignment.Center;
			txtRfidUid.TextChanged += txtRfidUid_TextChanged;
			// 
			// lblRfidStatus
			// 
			lblRfidStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblRfidStatus.ForeColor = Color.FromArgb(8, 80, 145);
			lblRfidStatus.Location = new Point(20, 347);
			lblRfidStatus.Name = "lblRfidStatus";
			lblRfidStatus.Size = new Size(378, 34);
			lblRfidStatus.Text = "WAITING FOR RFID CARD";
			lblRfidStatus.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// pnlPinCard
			// 
			pnlPinCard.BackColor = Color.White;
			pnlPinCard.BorderStyle = BorderStyle.FixedSingle;
			pnlPinCard.Controls.Add(lblPinStep);
			pnlPinCard.Controls.Add(lblPinHeading);
			pnlPinCard.Controls.Add(lblPinInstruction);
			pnlPinCard.Controls.Add(lblPinIndicator1);
			pnlPinCard.Controls.Add(lblPinIndicator2);
			pnlPinCard.Controls.Add(lblPinIndicator3);
			pnlPinCard.Controls.Add(lblPinIndicator4);
			pnlPinCard.Controls.Add(txtPin);
			pnlPinCard.Location = new Point(458, 74);
			pnlPinCard.Name = "pnlPinCard";
			pnlPinCard.Size = new Size(420, 440);
			pnlPinCard.Controls.Add(CreateKeypadButton("1", "1", new Point(30, 213), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("2", "2", new Point(150, 213), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("3", "3", new Point(270, 213), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("4", "4", new Point(30, 258), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("5", "5", new Point(150, 258), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("6", "6", new Point(270, 258), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("7", "7", new Point(30, 303), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("8", "8", new Point(150, 303), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("9", "9", new Point(270, 303), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("CLEAR", "CLEAR", new Point(30, 348), new Size(110, 38)));
			pnlPinCard.Controls.Add(CreateKeypadButton("0", "0", new Point(150, 348), new Size(110, 38)));
			pnlPinCard.Controls.Add(btnLogin);
			pnlPinCard.Controls.Add(CreateKeypadButton("BACKSPACE", "BACKSPACE", new Point(159, 177), new Size(102, 26)));
			// 
			// lblPinStep
			// 
			lblPinStep.BackColor = Color.FromArgb(8, 80, 145);
			lblPinStep.Dock = DockStyle.Top;
			lblPinStep.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
			lblPinStep.ForeColor = Color.White;
			lblPinStep.Height = 40;
			lblPinStep.Name = "lblPinStep";
			lblPinStep.Text = "STEP 2";
			lblPinStep.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// PIN card labels and input
			// 
			lblPinHeading.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
			lblPinHeading.ForeColor = Color.FromArgb(8, 39, 78);
			lblPinHeading.Location = new Point(15, 48);
			lblPinHeading.Name = "lblPinHeading";
			lblPinHeading.Size = new Size(388, 34);
			lblPinHeading.Text = "ENTER PASSCODE";
			lblPinHeading.TextAlign = ContentAlignment.MiddleCenter;
			lblPinInstruction.Font = new Font("Segoe UI", 9F);
			lblPinInstruction.ForeColor = Color.FromArgb(90, 100, 115);
			lblPinInstruction.Location = new Point(15, 80);
			lblPinInstruction.Name = "lblPinInstruction";
			lblPinInstruction.Size = new Size(388, 22);
			lblPinInstruction.Text = "Enter your PIN using the keypad.";
			lblPinInstruction.TextAlign = ContentAlignment.MiddleCenter;
			lblPinIndicator1.Font = new Font("Segoe UI Symbol", 15F, FontStyle.Bold);
			lblPinIndicator1.Location = new Point(133, 105);
			lblPinIndicator1.Size = new Size(34, 30);
			lblPinIndicator1.Text = "○";
			lblPinIndicator1.TextAlign = ContentAlignment.MiddleCenter;
			lblPinIndicator2.Font = lblPinIndicator1.Font;
			lblPinIndicator2.Location = new Point(174, 105);
			lblPinIndicator2.Size = new Size(34, 30);
			lblPinIndicator2.Text = "○";
			lblPinIndicator2.TextAlign = ContentAlignment.MiddleCenter;
			lblPinIndicator3.Font = lblPinIndicator1.Font;
			lblPinIndicator3.Location = new Point(215, 105);
			lblPinIndicator3.Size = new Size(34, 30);
			lblPinIndicator3.Text = "○";
			lblPinIndicator3.TextAlign = ContentAlignment.MiddleCenter;
			lblPinIndicator4.Font = lblPinIndicator1.Font;
			lblPinIndicator4.Location = new Point(256, 105);
			lblPinIndicator4.Size = new Size(34, 30);
			lblPinIndicator4.Text = "○";
			lblPinIndicator4.TextAlign = ContentAlignment.MiddleCenter;
			txtPin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
			txtPin.Location = new Point(130, 139);
			txtPin.MaxLength = 4;
			txtPin.Name = "txtPin";
			txtPin.PasswordChar = '*';
			txtPin.Size = new Size(160, 29);
			txtPin.TabIndex = 1;
			txtPin.TextAlign = HorizontalAlignment.Center;
			txtPin.TextChanged += txtPin_TextChanged;
			// 
			// pnlFooter
			// 
			pnlFooter.BackColor = Color.FromArgb(8, 52, 105);
			pnlFooter.Controls.Add(lblSecurity);
			pnlFooter.Controls.Add(lblSecuritySubtitle);
			pnlFooter.Controls.Add(lblDateTime);
			pnlFooter.Dock = DockStyle.Bottom;
			pnlFooter.Location = new Point(0, 676);
			pnlFooter.Name = "pnlFooter";
			pnlFooter.Size = new Size(1100, 64);
			// 
			// footer labels
			// 
			lblSecurity.AutoSize = true;
			lblSecurity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblSecurity.ForeColor = Color.White;
			lblSecurity.Location = new Point(24, 9);
			lblSecurity.Name = "lblSecurity";
			lblSecurity.Text = "SECURE SYSTEM";
			lblSecuritySubtitle.AutoSize = true;
			lblSecuritySubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblSecuritySubtitle.ForeColor = Color.White;
			lblSecuritySubtitle.Location = new Point(24, 23);
			lblSecuritySubtitle.Name = "lblSecuritySubtitle";
			lblSecuritySubtitle.Text = "Your security is our priority.";
			lblDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
			lblDateTime.Font = new Font("Segoe UI", 10F);
			lblDateTime.ForeColor = Color.White;
			lblDateTime.Location = new Point(810, 8);
			lblDateTime.Name = "lblDateTime";
			lblDateTime.Size = new Size(264, 48);
			lblDateTime.TextAlign = ContentAlignment.MiddleRight;
			// 
			// clockTimer
			// 
			clockTimer.Interval = 1000;
			clockTimer.Tick += clockTimer_Tick;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(248, 249, 251);
			ClientSize = new Size(1100, 740);
			Controls.Add(pnlMain);
			Controls.Add(pnlFooter);
			Controls.Add(pnlHeader);
			Font = new Font("Segoe UI", 10F);
			FormBorderStyle = FormBorderStyle.None;
			MinimumSize = new Size(960, 680);
			Name = "Form1";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Smart Cash Disbursement - Login";
			WindowState = FormWindowState.Maximized;
			Load += Form1_Load;
			ResumeLayout(false);
			pnlHeader.ResumeLayout(false);
			pnlHeader.PerformLayout();
			((System.ComponentModel.ISupportInitialize)pbSchoolIcon).EndInit();
			pnlRfidCard.ResumeLayout(false);
			pnlRfidCard.PerformLayout();
			pnlPinCard.ResumeLayout(false);
			pnlPinCard.PerformLayout();
			pnlFooter.ResumeLayout(false);
			pnlFooter.PerformLayout();
			pnlContent.ResumeLayout(false);
			pnlMain.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private Panel pnlHeader;
		private PictureBox pbSchoolIcon;
		private Label lblAppName;
		private Label lblAppSubtitle;
		private Panel pnlMain;
		private Panel pnlContent;
		private Label lblTitle;
		private Panel pnlTitleRuleLeft;
		private Panel pnlTitleRuleRight;
		private Panel pnlRfidCard;
		private Label lblRfidStep;
		private Panel pnlRfidIllustration;
		private Label lblRfidHeading;
		private Label lblRfidInstruction;
		private Label lblRfidInput;
		private TextBox txtRfidUid;
		private Label lblRfidStatus;
		private Panel pnlPinCard;
		private Label lblPinStep;
		private Label lblPinHeading;
		private Label lblPinInstruction;
		private Label lblPinIndicator1;
		private Label lblPinIndicator2;
		private Label lblPinIndicator3;
		private Label lblPinIndicator4;
		private TextBox txtPin;
		private Button btnLogin;
		private Panel pnlFooter;
		private Label lblSecurity;
		private Label lblSecuritySubtitle;
		private Label lblDateTime;
		private System.Windows.Forms.Timer clockTimer;
    }
}
