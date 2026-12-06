using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
    partial class BudgetingCounselingForm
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
			lblAppSubtitle = new Label();
			lblTitle = new Label();
			lblSection = new Label();
			lblInstruction = new Label();
			pnlTitleRuleLeft = new Panel();
			pnlTitleRuleRight = new Panel();
			pnlContent = new Panel();
			pnlMain = new Panel();
			pnlOptionA = new Panel();
			lblAIndex = new Label();
			lblATitle = new Label();
			lblADesc = new Label();
			pnlOptionB = new Panel();
			lblBIndex = new Label();
			lblBTitle = new Label();
			lblBDesc = new Label();
			pnlOptionC = new Panel();
			lblCIndex = new Label();
			lblCTitle = new Label();
			lblCDesc = new Label();
			pnlFooter = new Panel();
			securityFooter = new Panel();
			dateTimeLabel = new Label();
			lblFooterSubtitle = new Label();
			lblFooter = new Label();
			actionBar = new Panel();
			btnBack = new Button();
			clockTimer = new System.Windows.Forms.Timer(components);
			pnlHeader.SuspendLayout();
			((ISupportInitialize)pbSchoolIcon).BeginInit();
			pnlContent.SuspendLayout();
			pnlMain.SuspendLayout();
			pnlOptionA.SuspendLayout();
			pnlOptionB.SuspendLayout();
			pnlOptionC.SuspendLayout();
			pnlFooter.SuspendLayout();
			securityFooter.SuspendLayout();
			actionBar.SuspendLayout();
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
			pnlHeader.Size = new Size(800, 76);
			pnlHeader.TabIndex = 4;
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
			// lblTitle
			// 
			lblTitle.AutoSize = true;
			lblTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
			lblTitle.ForeColor = Color.FromArgb(8, 39, 78);
			lblTitle.Location = new Point(360, 20);
			lblTitle.Name = "lblTitle";
			lblTitle.Size = new Size(711, 47);
			lblTitle.TabIndex = 3;
			lblTitle.Text = "BUDGETING AND COUNSELING SERVICES";
			// 
			// lblSection
			// 
			lblSection.AutoSize = true;
			lblSection.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
			lblSection.ForeColor = Color.FromArgb(8, 39, 78);
			lblSection.Location = new Point(300, 55);
			lblSection.Name = "lblSection";
			lblSection.Size = new Size(239, 47);
			lblSection.TabIndex = 2;
			lblSection.Text = "DASHBOARD";
			// 
			// lblInstruction
			// 
			lblInstruction.AutoSize = true;
			lblInstruction.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
			lblInstruction.ForeColor = Color.FromArgb(8, 39, 78);
			lblInstruction.Location = new Point(140, 85);
			lblInstruction.Name = "lblInstruction";
			lblInstruction.Size = new Size(535, 31);
			lblInstruction.TabIndex = 1;
			lblInstruction.Text = "SELECT A COUNSELING OR BUDGETING OPTION:";
			lblInstruction.Click += lblInstruction_Click;
			// 
			// pnlTitleRuleLeft
			// 
			pnlTitleRuleLeft.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleLeft.Location = new Point(40, 35);
			pnlTitleRuleLeft.Name = "pnlTitleRuleLeft";
			pnlTitleRuleLeft.Size = new Size(200, 2);
			pnlTitleRuleLeft.TabIndex = 4;
			// 
			// pnlTitleRuleRight
			// 
			pnlTitleRuleRight.BackColor = Color.FromArgb(65, 112, 166);
			pnlTitleRuleRight.Location = new Point(560, 35);
			pnlTitleRuleRight.Name = "pnlTitleRuleRight";
			pnlTitleRuleRight.Size = new Size(200, 2);
			pnlTitleRuleRight.TabIndex = 5;
			// 
			// pnlContent
			// 
			pnlContent.AutoScroll = true;
			pnlContent.BackColor = Color.WhiteSmoke;
			pnlContent.Controls.Add(pnlMain);
			pnlContent.Controls.Add(lblInstruction);
			pnlContent.Controls.Add(lblSection);
			pnlContent.Controls.Add(lblTitle);
			pnlContent.Controls.Add(pnlTitleRuleLeft);
			pnlContent.Controls.Add(pnlTitleRuleRight);
			pnlContent.Dock = DockStyle.Fill;
			pnlContent.Location = new Point(0, 76);
			pnlContent.Name = "pnlContent";
			pnlContent.Size = new Size(800, 328);
			pnlContent.TabIndex = 0;
			// 
			// pnlMain
			// 
			pnlMain.Controls.Add(pnlOptionA);
			pnlMain.Controls.Add(pnlOptionB);
			pnlMain.Controls.Add(pnlOptionC);
			pnlMain.Location = new Point(40, 115);
			pnlMain.Name = "pnlMain";
			pnlMain.Size = new Size(720, 240);
			pnlMain.TabIndex = 0;
			// 
			// pnlOptionA
			// 
			pnlOptionA.BackColor = Color.White;
			pnlOptionA.BorderStyle = BorderStyle.FixedSingle;
			pnlOptionA.Controls.Add(lblAIndex);
			pnlOptionA.Controls.Add(lblATitle);
			pnlOptionA.Controls.Add(lblADesc);
			pnlOptionA.Cursor = Cursors.Hand;
			pnlOptionA.Location = new Point(0, 0);
			pnlOptionA.Name = "pnlOptionA";
			pnlOptionA.Size = new Size(220, 220);
			pnlOptionA.TabIndex = 0;
			pnlOptionA.Click += button1_Click;
			// 
			// lblAIndex
			// 
			lblAIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblAIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblAIndex.ForeColor = Color.White;
			lblAIndex.Location = new Point(20, 110);
			lblAIndex.Name = "lblAIndex";
			lblAIndex.Size = new Size(56, 56);
			lblAIndex.TabIndex = 0;
			lblAIndex.Text = "A";
			lblAIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblAIndex.Click += button1_Click;
			// 
			// lblATitle
			// 
			lblATitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblATitle.Location = new Point(70, 100);
			lblATitle.Name = "lblATitle";
			lblATitle.Size = new Size(130, 60);
			lblATitle.TabIndex = 0;
			lblATitle.Text = "GOAL PLANNING\r\nHUB";
			lblATitle.TextAlign = ContentAlignment.MiddleLeft;
			lblATitle.Click += button1_Click;
			// 
			// lblADesc
			// 
			lblADesc.Font = new Font("Segoe UI", 12F);
			lblADesc.Location = new Point(20, 160);
			lblADesc.Name = "lblADesc";
			lblADesc.Size = new Size(180, 40);
			lblADesc.TabIndex = 0;
			lblADesc.Text = "(SET AND TRACK CUSTOM SAVINGS TARGETS)";
			lblADesc.TextAlign = ContentAlignment.MiddleLeft;
			lblADesc.Click += button1_Click;
			// 
			// pnlOptionB
			// 
			pnlOptionB.BackColor = Color.White;
			pnlOptionB.BorderStyle = BorderStyle.FixedSingle;
			pnlOptionB.Controls.Add(lblBIndex);
			pnlOptionB.Controls.Add(lblBTitle);
			pnlOptionB.Controls.Add(lblBDesc);
			pnlOptionB.Cursor = Cursors.Hand;
			pnlOptionB.Location = new Point(250, 0);
			pnlOptionB.Name = "pnlOptionB";
			pnlOptionB.Size = new Size(220, 220);
			pnlOptionB.TabIndex = 1;
			pnlOptionB.Click += button2_Click;
			// 
			// lblBIndex
			// 
			lblBIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblBIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblBIndex.ForeColor = Color.White;
			lblBIndex.Location = new Point(20, 110);
			lblBIndex.Name = "lblBIndex";
			lblBIndex.Size = new Size(56, 56);
			lblBIndex.TabIndex = 0;
			lblBIndex.Text = "B";
			lblBIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblBIndex.Click += button2_Click;
			// 
			// lblBTitle
			// 
			lblBTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblBTitle.Location = new Point(70, 100);
			lblBTitle.Name = "lblBTitle";
			lblBTitle.Size = new Size(130, 60);
			lblBTitle.TabIndex = 0;
			lblBTitle.Text = "SPENDING\r\nANALYTICS";
			lblBTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblBTitle.Click += button2_Click;
			// 
			// lblBDesc
			// 
			lblBDesc.Font = new Font("Segoe UI", 12F);
			lblBDesc.Location = new Point(20, 160);
			lblBDesc.Name = "lblBDesc";
			lblBDesc.Size = new Size(180, 40);
			lblBDesc.TabIndex = 0;
			lblBDesc.Text = "(ANALYZE YOUR PAST SPENDING DATA)";
			lblBDesc.TextAlign = ContentAlignment.MiddleLeft;
			lblBDesc.Click += button2_Click;
			// 
			// pnlOptionC
			// 
			pnlOptionC.BackColor = Color.White;
			pnlOptionC.BorderStyle = BorderStyle.FixedSingle;
			pnlOptionC.Controls.Add(lblCIndex);
			pnlOptionC.Controls.Add(lblCTitle);
			pnlOptionC.Controls.Add(lblCDesc);
			pnlOptionC.Cursor = Cursors.Hand;
			pnlOptionC.Location = new Point(500, 0);
			pnlOptionC.Name = "pnlOptionC";
			pnlOptionC.Size = new Size(220, 220);
			pnlOptionC.TabIndex = 2;
			pnlOptionC.Click += button3_Click;
			// 
			// lblCIndex
			// 
			lblCIndex.BackColor = Color.FromArgb(8, 80, 145);
			lblCIndex.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
			lblCIndex.ForeColor = Color.White;
			lblCIndex.Location = new Point(20, 110);
			lblCIndex.Name = "lblCIndex";
			lblCIndex.Size = new Size(56, 56);
			lblCIndex.TabIndex = 0;
			lblCIndex.Text = "C";
			lblCIndex.TextAlign = ContentAlignment.MiddleCenter;
			lblCIndex.Click += button3_Click;
			// 
			// lblCTitle
			// 
			lblCTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
			lblCTitle.Location = new Point(70, 100);
			lblCTitle.Name = "lblCTitle";
			lblCTitle.Size = new Size(130, 60);
			lblCTitle.TabIndex = 0;
			lblCTitle.Text = "COUNSELING HUB\r\nAND RESOURCES";
			lblCTitle.TextAlign = ContentAlignment.MiddleLeft;
			lblCTitle.Click += button3_Click;
			// 
			// lblCDesc
			// 
			lblCDesc.Font = new Font("Segoe UI", 12F);
			lblCDesc.Location = new Point(20, 160);
			lblCDesc.Name = "lblCDesc";
			lblCDesc.Size = new Size(180, 40);
			lblCDesc.TabIndex = 0;
			lblCDesc.Text = "(REQUEST ADVICE AND ACCESS MATERIALS)";
			lblCDesc.TextAlign = ContentAlignment.MiddleLeft;
			lblCDesc.Click += button3_Click;
			// 
			// pnlFooter
			// 
			pnlFooter.BackColor = Color.FromArgb(8, 52, 105);
			pnlFooter.Controls.Add(securityFooter);
			pnlFooter.Controls.Add(actionBar);
			pnlFooter.Dock = DockStyle.Bottom;
			pnlFooter.Location = new Point(0, 404);
			pnlFooter.Name = "pnlFooter";
			pnlFooter.Size = new Size(800, 116);
			pnlFooter.TabIndex = 5;
			// 
			// securityFooter
			// 
			securityFooter.BackColor = Color.FromArgb(8, 52, 105);
			securityFooter.Controls.Add(dateTimeLabel);
			securityFooter.Controls.Add(lblFooterSubtitle);
			securityFooter.Controls.Add(lblFooter);
			securityFooter.Dock = DockStyle.Bottom;
			securityFooter.Location = new Point(0, 52);
			securityFooter.Name = "securityFooter";
			securityFooter.Size = new Size(800, 64);
			securityFooter.TabIndex = 0;
			// 
			// dateTimeLabel
			// 
			dateTimeLabel.Dock = DockStyle.Right;
			dateTimeLabel.Font = new Font("Segoe UI", 10F);
			dateTimeLabel.ForeColor = Color.White;
			dateTimeLabel.Location = new Point(500, 0);
			dateTimeLabel.Name = "dateTimeLabel";
			dateTimeLabel.Padding = new Padding(0, 0, 24, 0);
			dateTimeLabel.Size = new Size(300, 64);
			dateTimeLabel.TabIndex = 0;
			dateTimeLabel.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lblFooterSubtitle
			// 
			lblFooterSubtitle.AutoSize = true;
			lblFooterSubtitle.Font = new Font("Segoe UI", 9F);
			lblFooterSubtitle.ForeColor = Color.White;
			lblFooterSubtitle.Location = new Point(24, 26);
			lblFooterSubtitle.Name = "lblFooterSubtitle";
			lblFooterSubtitle.Size = new Size(151, 15);
			lblFooterSubtitle.TabIndex = 1;
			lblFooterSubtitle.Text = "Your security is our priority.";
			// 
			// lblFooter
			// 
			lblFooter.AutoSize = true;
			lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
			lblFooter.ForeColor = Color.White;
			lblFooter.Location = new Point(24, 8);
			lblFooter.Name = "lblFooter";
			lblFooter.Size = new Size(98, 15);
			lblFooter.TabIndex = 0;
			lblFooter.Text = "SECURE SYSTEM";
			// 
			// actionBar
			// 
			actionBar.BackColor = Color.FromArgb(8, 52, 105);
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
			btnBack.TabIndex = 1;
			btnBack.Text = "←  BACK";
			btnBack.UseVisualStyleBackColor = false;
			btnBack.Click += button4_Click;
			// 
			// clockTimer
			// 
			clockTimer.Interval = 1000;
			clockTimer.Tick += clockTimer_Tick;
			// 
			// BudgetingCounselingForm
			// 
			AutoScaleDimensions = new SizeF(12F, 30F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 520);
			Controls.Add(pnlContent);
			Controls.Add(pnlFooter);
			Controls.Add(pnlHeader);
			Font = new Font("Segoe UI", 16F);
			FormBorderStyle = FormBorderStyle.None;
			Name = "BudgetingCounselingForm";
			Text = "Budgeting & Counseling";
			TopMost = true;
			WindowState = FormWindowState.Maximized;
			FormClosed += BudgetingCounselingForm_FormClosed;
			Load += BudgetingCounselingForm_Load_1;
			pnlHeader.ResumeLayout(false);
			pnlHeader.PerformLayout();
			((ISupportInitialize)pbSchoolIcon).EndInit();
			pnlContent.ResumeLayout(false);
			pnlContent.PerformLayout();
			pnlMain.ResumeLayout(false);
			pnlOptionA.ResumeLayout(false);
			pnlOptionB.ResumeLayout(false);
			pnlOptionC.ResumeLayout(false);
			pnlFooter.ResumeLayout(false);
			securityFooter.ResumeLayout(false);
			securityFooter.PerformLayout();
			actionBar.ResumeLayout(false);
			ResumeLayout(false);
		}

		private Panel pnlHeader;
		private System.Windows.Forms.PictureBox pbSchoolIcon;
        private Label lblAppName;
        private Label lblAppSubtitle;
        private Label lblTitle;
        private Label lblSection;
        private Label lblInstruction;
		private Panel pnlTitleRuleLeft;
		private Panel pnlTitleRuleRight;
        private Panel pnlContent;
        private Panel pnlMain;
        private Panel pnlOptionA;
        private Label lblAIndex;
        private Label lblATitle;
        private Label lblADesc;
        private Panel pnlOptionB;
        private Label lblBIndex;
        private Label lblBTitle;
        private Label lblBDesc;
        private Panel pnlOptionC;
        private Label lblCIndex;
        private Label lblCTitle;
        private Label lblCDesc;
        private Panel pnlFooter;
        private Panel actionBar;
        private Panel securityFooter;
        private Label lblFooter;
        private Label lblFooterSubtitle;
        private Label dateTimeLabel;
        private Button btnBack;
        private System.Windows.Forms.Timer clockTimer;
    }
}
