using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
	public partial class WithdrawalForm : Form
	{
		private readonly int userId;
		private readonly Action endTransaction;
		private readonly BudgetRepository budgetRepo = new BudgetRepository();
		private readonly DecisionSupportSystem dss = new DecisionSupportSystem();
		private readonly System.Windows.Forms.Timer dateTimeTimer = new System.Windows.Forms.Timer();
		private string selectedCategory;
		private decimal pendingAmount;
		private decimal availableBalance;
		private bool isSaving;
		private string amountInput = string.Empty;
		private Form withdrawalDeclinedPrompt;

		public WithdrawalForm(int userId, Action endTransaction)
		{
			InitializeComponent();
			this.userId = userId;
			this.endTransaction = endTransaction;
			ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
			UpdateDateTimeLabel();
			dateTimeTimer.Interval = 1000;
			dateTimeTimer.Tick += DateTimeTimer_Tick;
			dateTimeTimer.Start();
			LoadAvailableBalance();
			Resize += WithdrawalForm_Resize;
			Shown += WithdrawalForm_Shown;
			pnlSecurityFooter.Resize += PnlSecurityFooter_Resize;
			actionBar.Resize += ActionBar_Resize;
			PositionClearButton();
			PositionConfirmButton();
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

					if (withdrawalDeclinedPrompt != null && !withdrawalDeclinedPrompt.IsDisposed)
					{
						if (key == '#')
							withdrawalDeclinedPrompt.DialogResult = DialogResult.OK;
						return;
					}

					if (isSaving)
						return;

					if (key >= '0' && key <= '9')
					{
						if (amountInput.Length < 8)
						{
							amountInput += key;
							txtAmount.Text = decimal.Parse(amountInput).ToString("F2");
							ClearPendingWithdrawal();
							selectedCategory = null;
							lblReview.Text = "Enter an amount, select a category, then press # to confirm.";
						}
						return;
					}

					switch (key)
					{
						case 'A': SelectCategory("Needs"); break;
						case 'B': SelectCategory("Wants"); break;
						case 'C': SelectCategory("Savings"); break;
						case 'D': ClearWithdrawalInput(); break;
						case '*': HandleBackNavigation(); break;
						case '#': ConfirmWithdrawal(); break;
					}
				}));
			}
			catch (InvalidOperationException)
			{
			}
		}

		private void ClearWithdrawalInput()
		{
			amountInput = string.Empty;
			txtAmount.Text = "0.00";
			selectedCategory = null;
			ClearPendingWithdrawal();
			lblAvailableBalance.Text = "Available balance:";
			lblAvailableBalanceValue.Text = "select a category";
			lblReview.Text = "Amount cleared. Enter an amount and select a category.";
		}

		private void HandleBackNavigation()
		{
			if (!string.IsNullOrEmpty(selectedCategory))
			{
				selectedCategory = null;
				ClearPendingWithdrawal();
				lblAvailableBalance.Text = "Available balance:";
			lblAvailableBalanceValue.Text = "select a category";
				lblReview.Text = "Category selection cleared. Choose a category and press # to confirm.";
				return;
			}

			if (amountInput.Length > 0 || txtAmount.Text != "0.00")
			{
				ClearWithdrawalInput();
				return;
			}

			Close();
		}

		private void button1_Click(object sender, EventArgs e) => SelectCategory("Needs");

		private void button2_Click(object sender, EventArgs e) => SelectCategory("Wants");

		private void button3_Click(object sender, EventArgs e) => SelectCategory("Savings");

		private void SelectCategory(string category)
		{
			if (isSaving)
				return;

			selectedCategory = category;
			ClearPendingWithdrawal();

			if (!TryGetAmount(out decimal amount))
			{
				lblReview.Text = $"Selected category: {category}. Enter a valid amount to continue.";
				return;
			}

			try
			{
				RefreshSelectedCategoryBalance();
				if (!dss.CanWithdraw(new BudgetCategory { Name = category, Allocated = availableBalance }, amount))
				{
					lblReview.Text = $"Insufficient {category} balance. Review the recommendation before retrying.";
					string recommendation = dss.GetInsufficientBalanceRecommendation(category, availableBalance, amount);
					ShowWithdrawalDeclinedPrompt(recommendation);
					return;
				}

				pendingAmount = amount;
				lblReview.Text = $"Selected {category}. Available: ₱{availableBalance:F2}. Press # to confirm withdrawal.";
			}
			catch (Exception)
			{
				ClearPendingWithdrawal();
				lblReview.Text = $"Selected category: {category}. The balance could not be checked.";
				MessageBox.Show("The selected category balance could not be loaded. Please try again.", "Balance Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ConfirmWithdrawal()
		{
			if (isSaving || string.IsNullOrEmpty(selectedCategory))
				return;

			if (!CashAmountValidator.IsValid(pendingAmount))
			{
				ClearPendingWithdrawal();
				ShowInvalidAmountPrompt("Withdrawals must be in multiples of ₱50.");
				return;
			}

			if (!TryGetAmount(out decimal enteredAmount))
			{
				ClearPendingWithdrawal();
				return;
			}

			if (enteredAmount != pendingAmount)
			{
				ClearPendingWithdrawal();
				MessageBox.Show("The withdrawal amount has changed. Please select a category again.", "Withdrawal Changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			isSaving = true;
			SetCategoryButtonsEnabled(false);
			try
			{
				decimal amount = pendingAmount;
				if (budgetRepo.TryWithdraw(userId, selectedCategory, amount, out decimal remainingBalance, out int transactionId, out DateTime transactionDateTime, out string failureReason, out bool insufficientBalance))
				{
					availableBalance = remainingBalance;
					lblAvailableBalance.Text = "Available balance:";
			lblAvailableBalanceValue.Text = $"₱{availableBalance:F2}";
					ResetWithdrawal();
					bool receiptNavigationStarted = false;
					var receipt = new WithdrawalReceiptForm(
						transactionId,
						transactionDateTime,
						amount,
						selectedCategory,
						remainingBalance,
						() =>
						{
							receiptNavigationStarted = true;
							Close();
						},
						() =>
						{
							receiptNavigationStarted = true;
							Close();
							endTransaction();
						});
					receipt.FormClosed += (_, _) =>
					{
						if (!receiptNavigationStarted && !IsDisposed)
						{
							Show();
							Activate();
						}
					};
					Hide();
					receipt.Show();
					return;
				}

				availableBalance = remainingBalance;
				lblAvailableBalance.Text = "Available balance:";
			lblAvailableBalanceValue.Text = $"₱{availableBalance:F2}";
				ClearPendingWithdrawal();
				if (insufficientBalance)
				{
					lblReview.Text = $"Insufficient {selectedCategory} balance. Review the recommendation before retrying.";
					string recommendation = dss.GetInsufficientBalanceRecommendation(selectedCategory, availableBalance, amount);
					ShowWithdrawalDeclinedPrompt(recommendation);
				}
				else
				{
					lblReview.Text = failureReason ?? "The withdrawal was declined. Please select a category again.";
					ShowWithdrawalDeclinedPrompt(failureReason ?? "The withdrawal was declined.");
				}
			}
			catch (Exception)
			{
				ClearPendingWithdrawal();
				MessageBox.Show("The withdrawal could not be saved. Please try again.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				isSaving = false;
				SetCategoryButtonsEnabled(true);
			}
		}

		private void ShowWithdrawalDeclinedPrompt(string message)
		{
			ShowKeypadConfirmPrompt("WITHDRAWAL DECLINED", message);
		}

		private void ShowInvalidAmountPrompt(string message)
		{
			ShowKeypadConfirmPrompt("INVALID AMOUNT", message);
		}

		private void ShowKeypadConfirmPrompt(string headingText, string message)
		{
			using (var prompt = new Form())
			{
				prompt.Text = headingText;
				prompt.StartPosition = FormStartPosition.CenterParent;
				prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
				prompt.MaximizeBox = false;
				prompt.MinimizeBox = false;
				prompt.ShowInTaskbar = false;
				prompt.ClientSize = new Size(520, 230);
				prompt.BackColor = Color.White;

				var heading = new Label
				{
					Text = headingText,
					Font = new Font("Segoe UI", 17F, FontStyle.Bold),
					ForeColor = Color.FromArgb(8, 39, 78),
					TextAlign = ContentAlignment.MiddleCenter,
					Bounds = new Rectangle(24, 22, 472, 38)
				};
				var details = new Label
				{
					Text = message + Environment.NewLine + Environment.NewLine + "Press # to return to the withdrawal form.",
					Font = new Font("Segoe UI", 10F),
					ForeColor = Color.FromArgb(55, 65, 80),
					TextAlign = ContentAlignment.MiddleCenter,
					Bounds = new Rectangle(28, 70, 464, 92)
				};
				var confirm = new Button
				{
					Text = "CONFIRM (#)",
					Font = new Font("Segoe UI", 10F, FontStyle.Bold),
					BackColor = Color.FromArgb(8, 80, 145),
					ForeColor = Color.White,
					FlatStyle = FlatStyle.Flat,
					Bounds = new Rectangle(180, 176, 160, 38),
					DialogResult = DialogResult.OK
				};
				confirm.FlatAppearance.BorderSize = 0;
				prompt.Controls.Add(heading);
				prompt.Controls.Add(details);
				prompt.Controls.Add(confirm);
				prompt.AcceptButton = confirm;

				withdrawalDeclinedPrompt = prompt;
				try
				{
					prompt.ShowDialog(this);
				}
				finally
				{
					withdrawalDeclinedPrompt = null;
				}
			}
		}

		private void SetCategoryButtonsEnabled(bool enabled)
		{
			pnlNeedsCard.Enabled = enabled;
			pnlWantsCard.Enabled = enabled;
			pnlSavingsCard.Enabled = enabled;
		}

		private bool TryGetAmount(out decimal amount)
		{
			string text = txtAmount.Text.Replace("P", "").Replace("₱", "").Trim();
			if (decimal.TryParse(text, out amount) && CashAmountValidator.IsValid(amount))
				return true;

			amount = 0;
			ShowInvalidAmountPrompt("Enter a valid amount in multiples of ₱50.");
			return false;
		}

		private void LoadAvailableBalance()
		{
			availableBalance = 0;
			lblAvailableBalance.Text = "Available balance:";
			lblAvailableBalanceValue.Text = "select a category";
		}

		private void RefreshSelectedCategoryBalance()
		{
			availableBalance = budgetRepo.GetCategoryBalance(userId, selectedCategory);
			lblAvailableBalance.Text = "Available balance:";
			lblAvailableBalanceValue.Text = $"₱{availableBalance:F2}";
		}

		private void ResetWithdrawal()
		{
			amountInput = string.Empty;
			txtAmount.Text = "0.00";
			ClearPendingWithdrawal();
			lblAvailableBalance.Text = "Available balance:";
			lblAvailableBalanceValue.Text = $"₱{availableBalance:F2}";
			lblReview.Text = $"Selected category: {selectedCategory}. Enter an amount and select a category to continue.";
		}

		private void ClearPendingWithdrawal()
		{
			pendingAmount = 0;
		}

		private void label2_Click(object sender, EventArgs e)
		{
		}

		private void label4_Click(object sender, EventArgs e)
		{
		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			HandleBackNavigation();
		}

		private void btnClear_Click(object sender, EventArgs e)
		{
			ClearWithdrawalInput();
		}

		private void btnConfirm_Click(object sender, EventArgs e)
		{
			ConfirmWithdrawal();
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
			dateTimeTimer.Stop();
			dateTimeTimer.Dispose();
			base.OnFormClosed(e);
		}

		private void DateTimeTimer_Tick(object sender, EventArgs e)
		{
			UpdateDateTimeLabel();
		}

		private void UpdateDateTimeLabel()
		{
			dateTimeLabel.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt");
			PositionDateTimeLabel();
		}

		private void PnlSecurityFooter_Resize(object sender, EventArgs e)
		{
			PositionDateTimeLabel();
		}

		private void ActionBar_Resize(object sender, EventArgs e)
		{
			PositionClearButton();
			PositionConfirmButton();
		}

		private void PositionClearButton()
		{
			if (actionBar != null && btnClear != null)
				btnClear.Left = (actionBar.ClientSize.Width - btnClear.Width) / 2;
		}

		private void PositionConfirmButton()
		{
			if (actionBar != null && btnConfirm != null)
				btnConfirm.Left = actionBar.ClientSize.Width - btnConfirm.Width - 24;
		}

		private void PositionDateTimeLabel()
		{
			dateTimeLabel.Left = Math.Max(24, pnlSecurityFooter.ClientSize.Width - dateTimeLabel.Width - 24);
		}

		private void WithdrawalForm_Resize(object sender, EventArgs e)
		{
			ApplyResponsiveLayout();
		}

		private void WithdrawalForm_Shown(object sender, EventArgs e)
		{
			ApplyResponsiveLayout();
		}

		private void ApplyResponsiveLayout()
		{
			if (pnlAmount == null || pnlNeedsCard == null || pnlWantsCard == null || pnlSavingsCard == null)
				return;

			int horizontalMargin = Math.Clamp(ClientSize.Width / 22, 24, 96);
			int contentWidth = Math.Max(1, ClientSize.Width - (horizontalMargin * 2));
			int contentLeft = horizontalMargin;
			int y = pnlHeader.Bottom + 28;

			label1.Location = new Point(contentLeft + (contentWidth - label1.Width) / 2, y);
			int ruleMargin = Math.Clamp(ClientSize.Width / 30, 24, 64);
			int ruleGap = Math.Max(20, ClientSize.Width / 60);
			int ruleTop = label1.Top + (label1.Height / 2);
			int leftRuleWidth = Math.Max(0, label1.Left - ruleMargin - ruleGap);
			int rightRuleLeft = label1.Right + ruleGap;
			int rightRuleWidth = Math.Max(0, ClientSize.Width - ruleMargin - rightRuleLeft);
			pnlTitleRuleLeft.Bounds = new Rectangle(ruleMargin, ruleTop, leftRuleWidth, 2);
			pnlTitleRuleRight.Bounds = new Rectangle(rightRuleLeft, ruleTop, rightRuleWidth, 2);
			pnlTitleRuleLeft.Visible = leftRuleWidth >= 16;
			pnlTitleRuleRight.Visible = rightRuleWidth >= 16;

			y = label1.Bottom + 4;
			label2.Location = new Point(contentLeft + (contentWidth - label2.Width) / 2, y);
			y = label2.Bottom + 10;
			label3.Location = new Point(contentLeft + (contentWidth - label3.Width) / 2, y);
			y = label3.Bottom + 8;

			int amountWidth = Math.Min(540, contentWidth);
			pnlAmount.Bounds = new Rectangle(contentLeft + (contentWidth - amountWidth) / 2, y, amountWidth, 52);
			y = pnlAmount.Bottom + 6;
			lblAmountHint.Location = new Point(contentLeft + (contentWidth - lblAmountHint.Width) / 2, y);
			y = lblAmountHint.Bottom + 8;

			int categoryGap = Math.Min(24, Math.Max(12, contentWidth / 24));
			int cardWidth = Math.Min(520, Math.Max(1, (contentWidth - categoryGap * 2) / 3));
			int categoryGroupWidth = cardWidth * 3 + categoryGap * 2;
			int categoryLeft = contentLeft + (contentWidth - categoryGroupWidth) / 2;
			label4.Location = new Point(categoryLeft, y);
			int balanceWidth = Math.Min(310, categoryGroupWidth);
			lblAvailableBalance.Bounds = new Rectangle(categoryLeft + categoryGroupWidth - balanceWidth, y, 142, 22);
			lblAvailableBalanceValue.Bounds = new Rectangle(categoryLeft + categoryGroupWidth - balanceWidth + 140, y, balanceWidth - 140, 22);
			y = Math.Max(label4.Bottom, lblAvailableBalance.Bottom) + 10;

			int cardHeight = Math.Clamp((int)((pnlFooter.Top - y - 64) * 0.64), 200, 320);
			LayoutCategoryCard(pnlNeedsCard, lblNeedsIndex, lblNeedsTitle, lblNeedsDescription, categoryLeft, y, cardWidth, cardHeight);
			LayoutCategoryCard(pnlWantsCard, lblWantsIndex, lblWantsTitle, lblWantsDescription, categoryLeft + cardWidth + categoryGap, y, cardWidth, cardHeight);
			LayoutCategoryCard(pnlSavingsCard, lblSavingsIndex, lblSavingsTitle, lblSavingsDescription, categoryLeft + (cardWidth + categoryGap) * 2, y, cardWidth, cardHeight);

			y += cardHeight + 14;
			lblReview.Bounds = new Rectangle(contentLeft, y, contentWidth, 44);
			PositionDateTimeLabel();
		}

		private void LayoutCategoryCard(Panel card, Label badge, Label title, Label description, int left, int top, int width, int height)
		{
			card.Bounds = new Rectangle(left, top, width, height);

			int padding = Math.Max(18, width / 22);
			int badgeSize = Math.Min(96, Math.Min((int)(width * 0.22), (int)(height * 0.28)));
			int titleHeight = Math.Max(48, (int)(height * 0.24));
			int descriptionHeight = Math.Max(60, (int)(height * 0.28));
			int textGap = Math.Max(8, padding / 2);
			int textBlockHeight = titleHeight + textGap + descriptionHeight;
			int textTop = Math.Max(padding, (height - textBlockHeight) / 2);
			int textLeft = padding + badgeSize + Math.Max(12, padding / 2);
			int textWidth = Math.Max(1, width - textLeft - padding);
			bool badgeDimensionsChanged = badge.Width != badgeSize || badge.Height != badgeSize;

			badge.Location = new Point(padding, textTop + (textBlockHeight - badgeSize) / 2);
			badge.Size = new Size(badgeSize, badgeSize);
			SetCategoryFontSize(badge, Math.Clamp(badgeSize * 0.28F, 22F, 28F));
			if (badgeDimensionsChanged)
			{
				badge.Region?.Dispose();
				using (var badgePath = new GraphicsPath())
				{
					badgePath.AddEllipse(0, 0, badgeSize, badgeSize);
					badge.Region = new Region(badgePath);
				}
			}

			title.Location = new Point(textLeft, textTop);
			title.Size = new Size(textWidth, titleHeight);
			SetCategoryFontSize(title, Math.Clamp(width * 0.055F, 18F, 22F));

			description.Location = new Point(textLeft, textTop + titleHeight + textGap);
			description.Size = new Size(textWidth, descriptionHeight);
			SetCategoryFontSize(description, Math.Clamp(width * 0.032F, 12F, 14F));
			SetCategoryFontStyle(description, FontStyle.Regular);
		}

		private void SetCategoryFontStyle(Label label, FontStyle style)
		{
			if (label.Font.Style == style)
				return;

			Font previousFont = label.Font;
			label.Font = new Font(previousFont, style);
			previousFont.Dispose();
		}

		private void SetCategoryFontSize(Label label, float size)
		{
			if (Math.Abs(label.Font.Size - size) < 0.1F)
				return;

			Font previousFont = label.Font;
			label.Font = new Font(previousFont.FontFamily, size, previousFont.Style, previousFont.Unit, previousFont.GdiCharSet, previousFont.GdiVerticalFont);
			previousFont.Dispose();
		}

		private void label1_Click(object sender, EventArgs e)
		{

		}
	}
}