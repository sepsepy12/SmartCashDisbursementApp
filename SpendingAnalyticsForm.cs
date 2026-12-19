using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	public partial class SpendingAnalyticsForm : Form
	{
		private readonly int userId;
		private readonly BudgetRepository budgetRepo = new BudgetRepository();
		private decimal monthlyCashIn;
		private decimal monthlyWithdrawn;
		private decimal dailyAverage;
		private List<AnalyticsCategory> categories = new List<AnalyticsCategory>();
		private List<DailySpending> dailySpending = new List<DailySpending>();
		private List<RecentTransaction> recentTransactions = new List<RecentTransaction>();
		private DateTime monthStart;
		private DateTime trendStart;
		private DateTime trendEnd;

		public SpendingAnalyticsForm(int userId)
		{
			InitializeComponent();
			this.userId = userId;
			ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
			FormClosed += (_, _) => ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
			lblTitle.Paint += lblTitle_Paint;
		}

		private void SpendingAnalyticsForm_Load(object sender, EventArgs e)
		{
			UpdateDateTime();
			clockTimer.Start();
			ApplyResponsiveLayout();
			RefreshAnalytics();
		}

		private void SpendingAnalyticsForm_Resize(object sender, EventArgs e) => ApplyResponsiveLayout();

		private void ApplyResponsiveLayout()
		{
			if (pnlScroll == null || pnlScroll.ClientSize.Width <= 0)
				return;

			const int margin = 20;
			const int gap = 20;
			int contentWidth = Math.Min(1500, Math.Max(0, pnlScroll.ClientSize.Width - 48));
			int contentLeft = Math.Max(24, (pnlScroll.ClientSize.Width - contentWidth) / 2);
			int columnWidth = Math.Max(0, contentWidth - margin * 2 - gap);
			int leftWidth = (int)Math.Round(columnWidth * 0.68);
			int rightWidth = columnWidth - leftWidth;
			int leftX = contentLeft + margin;
			int rightX = leftX + leftWidth + gap;

			pnlHeader.Width = pnlScroll.ClientSize.Width;
			lblTitle.Location = new Point(contentLeft + margin, 84);
			lblTitle.Width = Math.Max(1, contentWidth - margin * 2);
			lblSubtitle.Location = new Point(contentLeft + margin, 124);
			lblSubtitle.Width = Math.Max(1, contentWidth - margin * 2);
			pnlOverview.Location = new Point(leftX, pnlOverview.Top);
			pnlOverview.Width = leftWidth;
			pnlCategories.Location = new Point(leftX, pnlCategories.Top);
			pnlCategories.Width = leftWidth;
			pnlTrend.Location = new Point(leftX, pnlTrend.Top);
			pnlTrend.Width = leftWidth;
			pnlRecent.Location = new Point(rightX, pnlRecent.Top);
			pnlRecent.Width = rightWidth;
			pnlInsights.Location = new Point(rightX, pnlInsights.Top);
			pnlInsights.Width = rightWidth;
			lblDateTime.Location = new Point(Math.Max(24, pnlSecurityFooter.ClientSize.Width - lblDateTime.Width - 24), Math.Max(0, (pnlSecurityFooter.ClientSize.Height - lblDateTime.Height) / 2));

			int cardWidth = Math.Max(1, (pnlOverview.ClientSize.Width - 30 - 30) / 3);
			Control[] cards = { lblMonthlyCashIn.Parent, lblMonthlyWithdrawn.Parent, lblDailyAverage.Parent };
			for (int i = 0; i < cards.Length; i++)
			{
				cards[i].Left = 15 + i * (cardWidth + 15);
				cards[i].Width = cardWidth;
			}

			int chartWidth = Math.Min(300, Math.Max(180, (int)(leftWidth * 0.43)));
			pieChart.Width = chartWidth;
			categoryGrid.Left = pieChart.Right + 15;
			categoryGrid.Width = Math.Max(120, pnlCategories.ClientSize.Width - categoryGrid.Left - 15);
			lblCategoryEmpty.Left = categoryGrid.Left;
			lblTotalSpent.Left = categoryGrid.Left;
			trendChart.Width = Math.Max(120, pnlTrend.ClientSize.Width - 30);
			transactionGrid.Width = Math.Max(120, pnlRecent.ClientSize.Width - 30);
			transactionGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			transactionGrid.Columns["Type"].FillWeight = 18;
			transactionGrid.Columns["Section"].FillWeight = 34;
			transactionGrid.Columns["Amount"].FillWeight = 20;
			transactionGrid.Columns["Date"].FillWeight = 28;
			transactionGrid.Columns["Date"].MinimumWidth = 105;
			transactionGrid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
			transactionGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			lblTransactionEmpty.Left = Math.Max(15, (pnlRecent.ClientSize.Width - lblTransactionEmpty.Width) / 2);
			insightsList.Width = Math.Max(120, pnlInsights.ClientSize.Width - 30);
		}

		private void clockTimer_Tick(object sender, EventArgs e) => UpdateDateTime();

		private void SpendingAnalyticsForm_FormClosed(object sender, FormClosedEventArgs e) => clockTimer.Stop();

		private void Keypad_KeyPressed(char key)
		{
			if (IsDisposed || !IsHandleCreated)
				return;

			try
			{
				BeginInvoke(new Action(() =>
				{
					// A modal child page owns keypad input while it is open.
					if (IsDisposed || !Visible || !Enabled)
						return;

					if (key == 'A')
					{
						using (var history = new TransactionHistoryForm(userId))
							history.ShowDialog(this);
					}
					else if (key == '*')
					{
						btnBack.PerformClick();
					}
				}));
			}
			catch (InvalidOperationException) { }
		}

		private void UpdateDateTime() => lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt");

		private void lblTitle_Paint(object sender, PaintEventArgs e)
		{
			Size titleSize = TextRenderer.MeasureText(lblTitle.Text, lblTitle.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
			int titleStart = (lblTitle.ClientSize.Width - titleSize.Width) / 2;
			int titleEnd = titleStart + titleSize.Width;
			int lineY = lblTitle.ClientSize.Height / 2;
			const int edgePadding = 24;
			const int titleGap = 14;

			using (var pen = new Pen(Color.FromArgb(65, 112, 166), 2F))
			{
				if (titleStart > edgePadding + titleGap)
					e.Graphics.DrawLine(pen, edgePadding, lineY, titleStart - titleGap, lineY);

				if (titleEnd + titleGap < lblTitle.ClientSize.Width - edgePadding)
					e.Graphics.DrawLine(pen, titleEnd + titleGap, lineY, lblTitle.ClientSize.Width - edgePadding, lineY);
			}
		}

		private void insightsList_MeasureItem(object sender, MeasureItemEventArgs e)
		{
			if (e.Index < 0 || e.Index >= insightsList.Items.Count)
				return;

			// Consistent compact height for each minimalist category balance card.
			e.ItemHeight = 66;
		}

		private void insightsList_DrawItem(object sender, DrawItemEventArgs e)
		{
			if (e.Index < 0 || e.Index >= insightsList.Items.Count)
				return;

			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			e.Graphics.Clear(Color.White);

			var category = insightsList.Items[e.Index] as AnalyticsCategory;
			if (category == null)
			{
				TextRenderer.DrawText(e.Graphics, insightsList.Items[e.Index].ToString(),
					insightsList.Font, e.Bounds, Color.FromArgb(105, 115, 130),
					TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
				return;
			}

			Rectangle card = new Rectangle(e.Bounds.Left + 4, e.Bounds.Top + 4,
				Math.Max(1, e.Bounds.Width - 8), e.Bounds.Height - 8);
			using (var background = new SolidBrush(Color.FromArgb(248, 250, 252)))
			using (var border = new Pen(Color.FromArgb(228, 233, 240)))
			using (var accent = new SolidBrush(Color.FromArgb(35, 112, 205)))
			using (var path = new GraphicsPath())
			{
				int radius = 8;
				path.AddArc(card.Left, card.Top, radius, radius, 180, 90);
				path.AddArc(card.Right - radius, card.Top, radius, radius, 270, 90);
				path.AddArc(card.Right - radius, card.Bottom - radius, radius, radius, 0, 90);
				path.AddArc(card.Left, card.Bottom - radius, radius, radius, 90, 90);
				path.CloseFigure();
				e.Graphics.FillPath(background, path);
				e.Graphics.DrawPath(border, path);
				e.Graphics.FillRectangle(accent, card.Left, card.Top + 9, 3, Math.Max(1, card.Height - 18));
			}

			Rectangle nameBounds = new Rectangle(card.Left + 15, card.Top + 7, card.Width - 30, 18);
			Rectangle balanceBounds = new Rectangle(card.Left + 15, card.Top + 25, card.Width - 30, 25);
			using (var nameFont = new Font("Segoe UI", 9F, FontStyle.Bold))
			using (var balanceFont = new Font("Segoe UI", 12F, FontStyle.Bold))
			{
				TextRenderer.DrawText(e.Graphics, category.Name.ToUpperInvariant(), nameFont,
					nameBounds, Color.FromArgb(91, 105, 122),
					TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
				TextRenderer.DrawText(e.Graphics, FormatMoney(category.AvailableBalance), balanceFont,
					balanceBounds, Color.FromArgb(8, 52, 105),
					TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
			}
		}

		private void RefreshAnalytics()
		{
			try
			{
				monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
				DateTime nextMonthStart = monthStart.AddMonths(1);
				trendStart = DateTime.Today.AddDays(-13);
				trendEnd = DateTime.Today.AddDays(1);
				monthlyCashIn = budgetRepo.GetMonthlyTransactionTotal(userId, "deposit", monthStart, nextMonthStart);
				monthlyWithdrawn = budgetRepo.GetMonthlyTransactionTotal(userId, "withdrawal", monthStart, nextMonthStart);
				dailyAverage = monthlyWithdrawn / DateTime.Today.Day;
				categories = budgetRepo.GetAnalyticsCategories(userId, monthStart, nextMonthStart);
				List<DailySpending> recordedDailySpending = budgetRepo.GetDailyWithdrawals(userId, trendStart, trendEnd);
				dailySpending = EachDay(trendStart, trendEnd)
					.Select(date => new DailySpending
					{
						Date = date,
						Amount = recordedDailySpending.FirstOrDefault(item => item.Date.Date == date.Date)?.Amount ?? 0
					})
					.ToList();
				recentTransactions = budgetRepo.GetRecentTransactions(userId);
				PopulateControls();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Spending analytics could not be loaded.\n\n{ex.Message}", "Analytics Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void PopulateControls()
		{
			lblMonthlyCashIn.Text = FormatMoney(monthlyCashIn);
			lblMonthlyWithdrawn.Text = FormatMoney(monthlyWithdrawn);
			lblDailyAverage.Text = FormatMoney(dailyAverage);
			lblTotalSpent.Text = $"Total spent this month: {FormatMoney(monthlyWithdrawn)}";

			categoryGrid.Rows.Clear();
			foreach (AnalyticsCategory category in categories)
			{
				decimal percentage = monthlyWithdrawn == 0 ? 0 : category.MonthlyWithdrawals / monthlyWithdrawn * 100;
				categoryGrid.Rows.Add(category.Name, FormatMoney(category.MonthlyWithdrawals), $"{percentage:0.0}%", FormatMoney(category.AvailableBalance));
			}
			categoryGrid.Visible = monthlyWithdrawn > 0 && categories.Count > 0;
			lblCategoryEmpty.Text = monthlyWithdrawn > 0
				? "No budget categories are available for this month."
				: "No withdrawals are recorded for this month.";
			lblCategoryEmpty.Visible = !categoryGrid.Visible;

			transactionGrid.Rows.Clear();
			foreach (RecentTransaction transaction in recentTransactions)
			{
				transactionGrid.Rows.Add(
					transaction.Type.Equals("deposit", StringComparison.OrdinalIgnoreCase) ? "CASH IN" : "WITHDRAW",
					transaction.CategoryName,
					FormatMoney(transaction.Amount),
					transaction.CreatedAt.ToString("MMM d, yy h:mm tt"));
			}
			transactionGrid.Visible = recentTransactions.Count > 0;
			lblTransactionEmpty.Visible = recentTransactions.Count == 0;
			insightsList.Items.Clear();
			if (categories.Count == 0)
			{
				insightsList.Items.Add("No budget categories available.");
			}
			else
			{
				foreach (AnalyticsCategory category in categories)
					insightsList.Items.Add(category);
			}

			pieChart.Invalidate();
			trendChart.Invalidate();
		}

		private List<string> BuildInsights()
		{
			var insights = new List<string>();
			if (monthlyCashIn == 0 && monthlyWithdrawn == 0 && recentTransactions.Count == 0)
				return new List<string> { "No transaction history is available yet." };

			if (monthlyWithdrawn == 0)
				insights.Add("No withdrawals are recorded for this month.");

			AnalyticsCategory highest = categories.OrderByDescending(c => c.MonthlyWithdrawals).FirstOrDefault();
			if (highest != null && highest.MonthlyWithdrawals > 0)
			{
				decimal share = highest.MonthlyWithdrawals / monthlyWithdrawn * 100;
				insights.Add($"ATTENTION: {highest.Name} is your highest-spending section this month at {share:0.0}% of monthly withdrawals ({FormatMoney(highest.MonthlyWithdrawals)}).");
			}

			AnalyticsCategory noBalance = categories.FirstOrDefault(c => c.AvailableBalance <= 0);
			if (noBalance != null)
				insights.Add($"{noBalance.Name} has no available balance based on recorded deposits and withdrawals.");
			if (insights.Count == 0)
				insights.Add("There is not enough transaction data to generate additional insights.");

			return insights;
		}

		private static IEnumerable<DateTime> EachDay(DateTime start, DateTime exclusiveEnd)
		{
			for (DateTime day = start; day < exclusiveEnd; day = day.AddDays(1)) yield return day;
		}

		private static string FormatMoney(decimal amount) => $"₱{Math.Round(amount, 0):N0}";
		private void btnBack_Click(object sender, EventArgs e) => Close();

		private void pieChart_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			var spendingCategories = categories.Where(c => c.MonthlyWithdrawals > 0).ToList();
			decimal total = spendingCategories.Sum(c => c.MonthlyWithdrawals);
			if (total <= 0)
			{
				e.Graphics.DrawString("No withdrawals this month", Font, Brushes.Gray, 25, pieChart.Height / 2 - 10);
				return;
			}
			Rectangle bounds = new Rectangle(20, 15, Math.Min(pieChart.Width - 40, pieChart.Height - 30), Math.Min(pieChart.Width - 40, pieChart.Height - 30));
			float start = -90;
			Color[] colors = { Color.FromArgb(35, 112, 205), Color.FromArgb(80, 160, 45), Color.FromArgb(245, 140, 20) };
			for (int i = 0; i < spendingCategories.Count; i++)
			{
				float sweep = (float)(spendingCategories[i].MonthlyWithdrawals / total * 360);
				using (var brush = new SolidBrush(colors[i % colors.Length])) e.Graphics.FillPie(brush, bounds, start, sweep);
				start += sweep;
			}
			using (var legendBrush = new SolidBrush(Color.DimGray))
			{
				for (int i = 0; i < spendingCategories.Count; i++)
					e.Graphics.DrawString($"{spendingCategories[i].Name}: {spendingCategories[i].MonthlyWithdrawals / total:P0}", Font, legendBrush, bounds.Right + 8, 20 + i * 22);
			}
		}

		private void trendChart_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			Rectangle plot = new Rectangle(55, 15, Math.Max(1, trendChart.Width - 90), Math.Max(1, trendChart.Height - 50));
			using (var gridPen = new Pen(Color.Gainsboro))
			using (var axisPen = new Pen(Color.Gray))
			{
				e.Graphics.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
				e.Graphics.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
				for (int i = 1; i < 4; i++) e.Graphics.DrawLine(gridPen, plot.Left, plot.Top + plot.Height * i / 4, plot.Right, plot.Top + plot.Height * i / 4);
			}
			var points = dailySpending.Select(item => new { day = item.Date, amount = item.Amount }).ToList();
			decimal max = Math.Max(1, points.Max(p => p.amount));
			if (!points.Any(point => point.amount > 0))
			{
				e.Graphics.DrawString("No withdrawals recorded in the last 14 days", Font, Brushes.Gray, plot.Left + 20, plot.Top + plot.Height / 2 - 10);
				return;
			}
			if (points.Count > 1)
			{
				var coordinates = points.Select((p, i) => new PointF(plot.Left + i * plot.Width / (float)(points.Count - 1), plot.Bottom - (float)(p.amount / max) * plot.Height)).ToArray();
				using (var pen = new Pen(Color.FromArgb(30, 103, 205), 2)) e.Graphics.DrawLines(pen, coordinates);

				using (var labelBrush = new SolidBrush(Color.DimGray))
				{
					int labelStep = Math.Max(1, points.Count / 6);
					var labelIndexes = Enumerable.Range(0, points.Count).Where(i => i % labelStep == 0 || i == points.Count - 1).Distinct();
					foreach (int i in labelIndexes)
					{
						string dateLabel = points[i].day.ToString("MMM d");
						float x = coordinates[i].X - e.Graphics.MeasureString(dateLabel, Font).Width / 2;
						x = Math.Max(plot.Left, Math.Min(plot.Right - e.Graphics.MeasureString(dateLabel, Font).Width, x));
						e.Graphics.DrawString(dateLabel, Font, labelBrush, x, plot.Bottom + 5);
						if (points[i].amount > 0)
						{
							string amountLabel = $"₱{points[i].amount:N0}";
							float amountX = coordinates[i].X - e.Graphics.MeasureString(amountLabel, Font).Width / 2;
							amountX = Math.Max(plot.Left, Math.Min(plot.Right - e.Graphics.MeasureString(amountLabel, Font).Width, amountX));
							e.Graphics.DrawString(amountLabel, Font, labelBrush, amountX, Math.Max(plot.Top, coordinates[i].Y - 18));
						}
					}
				}
			}
			e.Graphics.DrawString($"₱{max:N0}", Font, Brushes.DimGray, 5, plot.Top - 5);
			e.Graphics.DrawString("₱0", Font, Brushes.DimGray, 20, plot.Bottom - 8);
		}
	}
}