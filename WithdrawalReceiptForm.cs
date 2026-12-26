using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	public sealed class WithdrawalReceiptForm : Form
	{
		private readonly int transactionId;
		private readonly DateTime transactionDateTime;
		private readonly decimal amount;
		private readonly string category;
		private readonly decimal remainingBalance;
		private readonly Action returnToHome;
		private readonly Action endTransaction;
		private readonly System.Windows.Forms.Timer clockTimer = new();
		private readonly Panel header = new();
		private readonly Panel content = new();
		private readonly Panel footer = new();
		private readonly Panel logoIcon = new();
		private readonly Label dateTimeLabel = new();
		private readonly Label dashboardLabel = new();
		private readonly Panel leftRule = new();
		private readonly Panel rightRule = new();
		private readonly Label completeLabel = new();
		private readonly Label thankYouLabel = new();
		private readonly Label messageLabel = new();
		private readonly ReceiptCardPanel receiptCard = new();
		private readonly Label[] detailLabels = new Label[6];
		private readonly Label[] detailValues = new Label[6];
		private readonly Label closingLabel = new();
		private readonly Button homeButton = new();
		private readonly Button endButton = new();
		private bool navigationStarted;
		private readonly Label homeIcon = new();
		private readonly Label endIcon = new();

		public WithdrawalReceiptForm(
			int transactionId,
			DateTime transactionDateTime,
			decimal amount,
			string category,
			decimal remainingBalance,
			Action returnToHome,
			Action endTransaction)
		{
			this.transactionId = transactionId;
			this.transactionDateTime = transactionDateTime;
			this.amount = amount;
			this.category = category;
			this.remainingBalance = remainingBalance;
			this.returnToHome = returnToHome;
			this.endTransaction = endTransaction;

			ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
			InitializeReceiptLayout();
			UpdateDateTime();
			clockTimer.Interval = 1000;
			clockTimer.Tick += (_, _) => UpdateDateTime();
			clockTimer.Start();
			Resize += (_, _) => ApplyResponsiveLayout();
			ApplyResponsiveLayout();
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
			clockTimer.Stop();
			clockTimer.Dispose();
			base.OnFormClosed(e);
		}

		private void InitializeReceiptLayout()
		{
			Text = "Withdrawal Receipt";
			Name = "WithdrawalReceiptForm";
			BackColor = Color.FromArgb(248, 249, 251);
			Font = new Font("Segoe UI", 10F);
			FormBorderStyle = FormBorderStyle.None;
			WindowState = FormWindowState.Maximized;
			ClientSize = new Size(1366, 768);

			header.BackColor = Color.FromArgb(7, 57, 113);
			header.Dock = DockStyle.Top;
			header.Height = 76;
			logoIcon.BackColor = Color.Transparent;
			logoIcon.Location = new Point(32, 13);
			logoIcon.Size = new Size(44, 44);
			logoIcon.Paint += LogoIcon_Paint;
			header.Controls.Add(logoIcon);
			header.Controls.Add(CreateLabel("SMART CASH DISBURSEMENT", 88, 10, 470, 32, 17F, FontStyle.Bold, Color.White, ContentAlignment.MiddleLeft));
			header.Controls.Add(CreateLabel("BUDGETING MACHINE", 90, 40, 260, 22, 11F, FontStyle.Bold, Color.FromArgb(164, 213, 255), ContentAlignment.MiddleLeft));

			content.Dock = DockStyle.Fill;
			content.BackColor = Color.FromArgb(248, 249, 251);

			dashboardLabel.Text = "RECEIPT";
			dashboardLabel.Font = new Font("Segoe UI", 15F, FontStyle.Regular);
			dashboardLabel.ForeColor = Color.FromArgb(13, 49, 108);
			dashboardLabel.TextAlign = ContentAlignment.MiddleCenter;
			leftRule.BackColor = Color.FromArgb(13, 49, 108);
			rightRule.BackColor = Color.FromArgb(13, 49, 108);

			completeLabel.Text = "TRANSACTION COMPLETE";
			completeLabel.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
			completeLabel.ForeColor = Color.FromArgb(8, 52, 105);
			completeLabel.TextAlign = ContentAlignment.MiddleCenter;
			thankYouLabel.Text = "THANK YOU";
			thankYouLabel.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
			thankYouLabel.ForeColor = Color.FromArgb(112, 112, 112);
			thankYouLabel.TextAlign = ContentAlignment.MiddleCenter;
			messageLabel.Text = "Thank you! Please find your transaction details below.";
			messageLabel.Font = new Font("Segoe UI", 10F);
			messageLabel.ForeColor = Color.FromArgb(22, 38, 68);
			messageLabel.TextAlign = ContentAlignment.MiddleCenter;

			receiptCard.BackColor = Color.White;
			receiptCard.BorderColor = Color.FromArgb(215, 215, 215);
			receiptCard.Radius = 8;
			receiptCard.Paint += ReceiptCard_Paint;

			string[] labels = { "Transaction ID:", "Date:", "Time:", "Amount Disbursed:", "Category:", "Remaining Balance:" };
			for (int i = 0; i < labels.Length; i++)
			{
				detailLabels[i] = CreateLabel(labels[i], 24, 14 + i * 26, 260, 26, 11F, FontStyle.Regular, Color.FromArgb(30, 30, 30), ContentAlignment.MiddleLeft);
				detailValues[i] = CreateLabel(string.Empty, 284, 14 + i * 26, 300, 26, 11F, FontStyle.Regular, Color.FromArgb(30, 30, 30), ContentAlignment.MiddleRight);
				receiptCard.Controls.Add(detailLabels[i]);
				receiptCard.Controls.Add(detailValues[i]);
			}
			closingLabel.Text = "Thank you for using Smart Cash Disbursement.";
			closingLabel.Font = new Font("Segoe UI", 10F);
			closingLabel.ForeColor = Color.FromArgb(30, 30, 30);
			closingLabel.TextAlign = ContentAlignment.MiddleCenter;
			receiptCard.Controls.Add(closingLabel);

			detailValues[0].Text = transactionId.ToString(CultureInfo.InvariantCulture);
			detailValues[1].Text = transactionDateTime.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
			detailValues[2].Text = transactionDateTime.ToString("hh:mm tt", CultureInfo.InvariantCulture);
			detailValues[3].Text = amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
			detailValues[4].Text = category;
			detailValues[5].Text = remainingBalance.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));

			ConfigureActionButton(homeButton, "A. RETURN TO HOME", (_, _) => Navigate(returnToHome));
			ConfigureActionButton(endButton, "B. END TRANSACTION", (_, _) => Navigate(endTransaction));
			homeIcon.Text = "⌂";
			endIcon.Text = "⇥";
			foreach (Label icon in new[] { homeIcon, endIcon })
			{
				icon.Font = new Font("Segoe UI Symbol", 32F, FontStyle.Regular);
				icon.ForeColor = Color.FromArgb(8, 52, 105);
				icon.TextAlign = ContentAlignment.MiddleCenter;
			}

			content.Controls.AddRange(new Control[]
			{
				dashboardLabel, leftRule, rightRule, completeLabel, thankYouLabel,
				messageLabel, receiptCard, homeButton, endButton, homeIcon, endIcon
			});

			footer.BackColor = Color.FromArgb(8, 52, 105);
			footer.Dock = DockStyle.Bottom;
			footer.Height = 64;
			footer.Controls.Add(CreateLabel("SECURE SYSTEM", 24, 9, 250, 20, 9F, FontStyle.Bold, Color.White, ContentAlignment.MiddleLeft));
			footer.Controls.Add(CreateLabel("Your security is our priority.", 24, 29, 300, 20, 9F, FontStyle.Regular, Color.FromArgb(206, 225, 246), ContentAlignment.MiddleLeft));
			dateTimeLabel.Font = new Font("Segoe UI", 10F);
			dateTimeLabel.ForeColor = Color.White;
			dateTimeLabel.TextAlign = ContentAlignment.MiddleRight;
			footer.Controls.Add(dateTimeLabel);

			Controls.Add(content);
			Controls.Add(footer);
			Controls.Add(header);
		}

		private static Label CreateLabel(string text, int x, int y, int width, int height, float fontSize, FontStyle style, Color color, ContentAlignment alignment)
		{
			return new Label
			{
				Text = text,
				Location = new Point(x, y),
				Size = new Size(width, height),
				Font = new Font("Segoe UI", fontSize, style),
				ForeColor = color,
				TextAlign = alignment
			};
		}

		private static void ConfigureActionButton(Button button, string text, EventHandler clickHandler)
		{
			button.Text = text;
			button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
			button.ForeColor = Color.White;
			button.BackColor = Color.FromArgb(29, 83, 133);
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 70, 118);
			button.Cursor = Cursors.Hand;
			button.Click += clickHandler;
		}

		private void ApplyResponsiveLayout()
		{
			if (content.ClientSize.Width <= 0 || content.ClientSize.Height <= 0)
				return;

			int width = content.ClientSize.Width;
			int contentWidth = Math.Max(0, width - 48);
			int contentHeight = content.ClientSize.Height;
			int center = width / 2;
			const int headingHeight = 153;
			const int cardHeight = 232;
			const int actionsHeight = 91;
			const int minimumSectionGap = 18;
			int minimumGroupHeight = headingHeight + cardHeight + actionsHeight + minimumSectionGap * 2;
			int targetGroupHeight = Math.Min(contentHeight - 24, Math.Max(minimumGroupHeight, (int)(contentHeight * 0.86)));
			int extraSpacing = Math.Max(0, targetGroupHeight - minimumGroupHeight);
			int sectionGap = minimumSectionGap + extraSpacing / 2;
			int groupHeight = headingHeight + cardHeight + actionsHeight + sectionGap * 2;
			int top = Math.Max(12, (contentHeight - groupHeight) / 2);
			int cardWidth = Math.Min(660, contentWidth);

			dashboardLabel.Bounds = new Rectangle(center - 100, top, 200, 30);
			leftRule.Bounds = new Rectangle(24, top + 14, Math.Max(0, center - 120), 2);
			rightRule.Bounds = new Rectangle(center + 120, top + 14, Math.Max(0, width - center - 144), 2);
			completeLabel.Bounds = new Rectangle(24, top + 34, contentWidth, 44);
			thankYouLabel.Bounds = new Rectangle(24, top + 76, contentWidth, 48);
			messageLabel.Bounds = new Rectangle(24, top + 126, contentWidth, 27);
			int cardTop = top + headingHeight + sectionGap;
			receiptCard.Bounds = new Rectangle(center - cardWidth / 2, cardTop, cardWidth, cardHeight);

			int innerWidth = Math.Max(0, cardWidth - 48);
			int labelWidth = Math.Min(260, innerWidth / 2);
			int valueWidth = Math.Max(0, innerWidth - labelWidth);
			for (int i = 0; i < detailLabels.Length; i++)
			{
				detailLabels[i].Bounds = new Rectangle(24, 14 + i * 26, labelWidth, 26);
				detailValues[i].Bounds = new Rectangle(24 + labelWidth, 14 + i * 26, valueWidth, 26);
			}
			closingLabel.Bounds = new Rectangle(24, cardHeight - 46, innerWidth, 28);

			int buttonWidth = Math.Min(300, Math.Max(0, (contentWidth - 28) / 2));
			int buttonGap = Math.Max(20, Math.Min(48, contentWidth - buttonWidth * 2));
			int buttonGroupWidth = buttonWidth * 2 + buttonGap;
			int buttonLeft = center - buttonGroupWidth / 2;
			int buttonTop = cardTop + cardHeight + sectionGap;
			homeButton.Bounds = new Rectangle(buttonLeft, buttonTop, buttonWidth, 48);
			endButton.Bounds = new Rectangle(buttonLeft + buttonWidth + buttonGap, buttonTop, buttonWidth, 48);
			homeIcon.Bounds = new Rectangle(buttonLeft, buttonTop + 49, buttonWidth, 42);
			endIcon.Bounds = new Rectangle(buttonLeft + buttonWidth + buttonGap, buttonTop + 49, buttonWidth, 42);

			dateTimeLabel.Bounds = new Rectangle(Math.Max(300, footer.ClientSize.Width - 440), 18, Math.Min(416, footer.ClientSize.Width - 324), 28);
		}

		private void Keypad_KeyPressed(char key)
		{
			if (IsDisposed || !IsHandleCreated)
				return;

			try
			{
				BeginInvoke(new Action(() =>
				{
					if (IsDisposed || !Visible || navigationStarted)
						return;

					if (key == 'A')
						homeButton.PerformClick();
					else if (key == 'B')
						endButton.PerformClick();
				}));
			}
			catch (InvalidOperationException)
			{
			}
		}

		private void UpdateDateTime()
		{
			dateTimeLabel.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt", CultureInfo.InvariantCulture);
		}

		private void Navigate(Action action)
		{
			if (navigationStarted)
				return;

			navigationStarted = true;
			action();
			Close();
		}

		private void LogoIcon_Paint(object? sender, PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using var pen = new Pen(Color.White, 2F);
			e.Graphics.DrawRoundedRectangle(pen, new Rectangle(4, 7, 36, 28), new Size(4, 4));
			e.Graphics.DrawLine(pen, 5, 15, 39, 15);
			e.Graphics.DrawEllipse(pen, 29, 23, 5, 5);
			e.Graphics.DrawLine(pen, 9, 25, 16, 25);
			e.Graphics.DrawLine(pen, 9, 30, 19, 30);
		}

		private void ReceiptCard_Paint(object? sender, PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using var pen = new Pen(Color.FromArgb(210, 210, 210), 1F) { DashStyle = DashStyle.Dash };
			int separatorY = receiptCard.Height - 54;
			e.Graphics.DrawLine(pen, 24, separatorY, receiptCard.Width - 24, separatorY);
		}

		private sealed class ReceiptCardPanel : Panel
		{
			public Color BorderColor { get; set; } = Color.LightGray;
			public int Radius { get; set; } = 8;

			protected override void OnPaint(PaintEventArgs e)
			{
				base.OnPaint(e);
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using var path = CreateRoundedPath(new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), Radius);
				using var pen = new Pen(BorderColor, 1F);
				e.Graphics.DrawPath(pen, path);
			}

			private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
			{
				int diameter = radius * 2;
				var path = new GraphicsPath();
				path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
				path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
				path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
				path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
				path.CloseFigure();
				return path;
			}
		}
	}
}
