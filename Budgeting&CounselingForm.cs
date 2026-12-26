using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	public partial class BudgetingCounselingForm : Form
	{
		private int userId;

		public BudgetingCounselingForm(int userId)
		{
			InitializeComponent();
			this.userId = userId;
			ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
			UpdateDateTime();
			clockTimer.Start();
			Resize += BudgetingCounselingForm_Resize;
			Shown += BudgetingCounselingForm_Shown;
			ApplyResponsiveLayout();
		}

		private void Keypad_KeyPressed(char key)
		{
			if (IsDisposed || !IsHandleCreated)
				return;

			try
			{
				BeginInvoke(new Action(() =>
				{
					if (IsDisposed || !Visible)
						return;

					switch (key)
					{
						case 'A': button1_Click(this, EventArgs.Empty); break;
						case 'B': button2_Click(this, EventArgs.Empty); break;
						case 'C': button3_Click(this, EventArgs.Empty); break;
						case '*': button4_Click(this, EventArgs.Empty); break;
					}
				}));
			}
			catch (InvalidOperationException)
			{
			}
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
			base.OnFormClosed(e);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			// A. Goal Planning
			this.Hide();
			var goalForm = new GoalPlanningForm(userId);
			goalForm.FormClosed += (s, args) => this.Show();
			goalForm.Show();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			// B. Spending Analytics
			this.Hide();
			var analyticsForm = new SpendingAnalyticsForm(userId);
			analyticsForm.FormClosed += (s, args) => this.Show();
			analyticsForm.Show();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			// C. Counseling hub placeholder
			this.Hide();
			var counselinghubForm = new CounselingHub_Resources(userId);
			counselinghubForm.FormClosed += (s, args) => this.Show();
			counselinghubForm.Show();
		}

		private void button5_Click(object sender, EventArgs e)
		{
			// Confirm (no-op because buttons A/B/C navigate immediately)
			MessageBox.Show("Use the A/B/C buttons to open the corresponding section.");
		}

		private void button4_Click(object sender, EventArgs e)
		{
			// Back
			this.Close();
		}

		private void BudgetingCounselingForm_Load(object sender, EventArgs e)
		{
			// Optional: initialize UI state
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void BudgetingCounselingForm_Load_1(object sender, EventArgs e)
		{

		}

		private void BudgetingCounselingForm_Resize(object sender, EventArgs e)
		{
			ApplyResponsiveLayout();
		}

		private void BudgetingCounselingForm_Shown(object sender, EventArgs e)
		{
			ApplyResponsiveLayout();
		}

		private void clockTimer_Tick(object sender, EventArgs e)
		{
			UpdateDateTime();
		}

		private void BudgetingCounselingForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			clockTimer.Stop();
		}

		private void UpdateDateTime()
		{
			dateTimeLabel.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt");
		}

		private void ApplyResponsiveLayout()
		{
			if (pnlContent == null || pnlMain == null || lblTitle == null || lblSection == null || lblInstruction == null || pnlTitleRuleLeft == null || pnlTitleRuleRight == null)
				return;

			int contentWidth = pnlContent.ClientSize.Width;
			int contentHeight = pnlContent.ClientSize.Height;

			lblTitle.Left = (contentWidth - lblTitle.Width) / 2;
			lblTitle.Top = 14;
			lblSection.Left = (contentWidth - lblSection.Width) / 2;
			lblSection.Top = lblTitle.Bottom + 8;
			lblInstruction.Left = (contentWidth - lblInstruction.Width) / 2;
			lblInstruction.Top = lblSection.Bottom + 6;

			int ruleMargin = Math.Clamp(contentWidth / 30, 24, 64);
			int ruleGap = Math.Max(20, contentWidth / 60);
			int ruleTop = lblTitle.Top + (lblTitle.Height / 2);
			int leftRuleWidth = Math.Max(0, lblTitle.Left - ruleMargin - ruleGap);
			int rightRuleLeft = lblTitle.Right + ruleGap;
			int rightRuleWidth = Math.Max(0, contentWidth - ruleMargin - rightRuleLeft);
			pnlTitleRuleLeft.Bounds = new Rectangle(ruleMargin, ruleTop, leftRuleWidth, 2);
			pnlTitleRuleRight.Bounds = new Rectangle(rightRuleLeft, ruleTop, rightRuleWidth, 2);
			pnlTitleRuleLeft.Visible = leftRuleWidth >= 16;
			pnlTitleRuleRight.Visible = rightRuleWidth >= 16;

			int horizontalMargin = Math.Clamp(contentWidth / 22, 24, 96);
			int spacing = Math.Clamp(contentWidth / 32, 20, 48);
			int cardWidth = Math.Min(520, (contentWidth - (horizontalMargin * 2) - (spacing * 2)) / 3);
			if (cardWidth <= 0)
				return;

			int cardHeight = Math.Min(360, Math.Max(220, contentHeight / 2));
			int groupWidth = (cardWidth * 3) + (spacing * 2);
			pnlMain.Size = new System.Drawing.Size(groupWidth, cardHeight);
			pnlMain.Left = Math.Max(0, (contentWidth - groupWidth) / 2);

			pnlMain.Top = Math.Max(lblInstruction.Bottom + 18, (contentHeight - cardHeight) / 2);
			lblInstruction.Top = pnlMain.Top - lblInstruction.Height - 18;

			LayoutOptionCard(pnlOptionA, lblAIndex, lblATitle, lblADesc, 0, cardWidth, cardHeight, 22F);
			LayoutOptionCard(pnlOptionB, lblBIndex, lblBTitle, lblBDesc, cardWidth + spacing, cardWidth, cardHeight, 22F);
			LayoutOptionCard(pnlOptionC, lblCIndex, lblCTitle, lblCDesc, (cardWidth + spacing) * 2, cardWidth, cardHeight, 22F);
		}

		private void LayoutOptionCard(Panel card, Label badge, Label title, Label description, int left, int width, int height, float fontSize)
		{
			card.Location = new System.Drawing.Point(left, 0);
			card.Size = new System.Drawing.Size(width, height);

			int padding = Math.Max(14, width / 22);
			int badgeSize = Math.Min(96, Math.Min((int)(width * 0.22), (int)(height * 0.28)));
			int titleHeight = Math.Max(56, (int)(height * 0.25));
			int descriptionHeight = Math.Max(44, (int)(height * 0.22));
			int textGap = Math.Max(8, padding / 2);
			int contentHeight = titleHeight + textGap + descriptionHeight;
			int contentTop = Math.Max(padding, (height - contentHeight) / 2);
			int badgeLeft = padding;
			int textLeft = badgeLeft + badgeSize + Math.Max(12, padding / 2);
			int textWidth = Math.Max(1, width - textLeft - padding);
			bool badgeDimensionsChanged = badge.Width != badgeSize || badge.Height != badgeSize;

			badge.Location = new System.Drawing.Point(badgeLeft, contentTop + (contentHeight - badgeSize) / 2);
			badge.Size = new System.Drawing.Size(badgeSize, badgeSize);
			SetFontSize(badge, Math.Clamp(badgeSize * 0.28F, 22F, 28F));
			if (badgeDimensionsChanged)
			{
				badge.Region?.Dispose();
				using (var badgePath = new GraphicsPath())
				{
					badgePath.AddEllipse(0, 0, badgeSize, badgeSize);
					badge.Region = new System.Drawing.Region(badgePath);
				}
			}

			title.Location = new System.Drawing.Point(textLeft, contentTop);
			title.Size = new System.Drawing.Size(textWidth, titleHeight);
			SetFontSize(title, Math.Clamp(width * 0.055F, fontSize - 2F, fontSize));

			description.Location = new System.Drawing.Point(textLeft, contentTop + titleHeight + textGap);
			description.Size = new System.Drawing.Size(textWidth, descriptionHeight);
			SetFontSize(description, Math.Clamp(width * 0.032F, 12F, 14F));
		}

		private void SetFontSize(Label label, float size)
		{
			if (Math.Abs(label.Font.Size - size) < 0.1F)
				return;

			Font previousFont = label.Font;
			label.Font = new Font(previousFont.FontFamily, size, previousFont.Style, previousFont.Unit, previousFont.GdiCharSet, previousFont.GdiVerticalFont);
			previousFont.Dispose();
		}

		private void lblInstruction_Click(object sender, EventArgs e)
		{

		}
	}
}
