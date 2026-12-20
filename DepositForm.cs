using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SmartCashDisbursementApp
{
    public partial class DepositForm : Form
    {
        private readonly int userId;
        private readonly BudgetRepository budgetRepo = new BudgetRepository();
        private readonly DecisionSupportSystem dss = new DecisionSupportSystem();
        private Dictionary<string, decimal> pendingAllocation;
        private string pendingSpecificCategory;
        private decimal pendingSpecificAmount;
        private decimal pendingDepositAmount;
        private string selectedMethod;
        private bool isSaving;
        private string amountInput = string.Empty;
        private AppNotificationForm? activeNotification;

        public DepositForm(int userId)
        {
            InitializeComponent();
            ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
            btnConfirm.Parent = pnlActionBar;
            pnlFooter.Visible = true;
            pnlActionBar.Visible = true;
            btnConfirm.Visible = true;
            btnConfirm.BringToFront();
            this.userId = userId;
            UpdateDateTime();
            clockTimer.Start();
            Shown += DepositForm_Shown;
            Resize += DepositForm_Resize;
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
                    // Notifications are acknowledged with # from the existing Arduino keypad.
                    if (activeNotification != null && !activeNotification.IsDisposed)
                    {
                        if (key == '#')
                            activeNotification.DialogResult = DialogResult.OK;
                        return;
                    }

                    // Do not let the deposit page consume keys while administrator authorization is open.
                    if (IsDisposed || !Visible || isSaving)
                        return;

                    if (key >= '0' && key <= '9')
                    {
                        if (amountInput.Length < 8)
                        {
                            amountInput += key;
                            txtAmountDisplay.Text = decimal.Parse(amountInput).ToString("F2");
                            ClearPendingDepositState();
                        }
                        return;
                    }

                    switch (key)
                    {
                        case 'A':
                            if (pnlCategorySelection.Visible && selectedMethod == "Specific")
                                SelectSpecificCategory("Needs");
                            else
                                button1_Click(this, EventArgs.Empty);
                            break;
                        case 'B':
                            if (pnlCategorySelection.Visible && selectedMethod == "Specific")
                                SelectSpecificCategory("Wants");
                            else
                                button5_Click(this, EventArgs.Empty);
                            break;
                        case 'C':
                            if (pnlCategorySelection.Visible && selectedMethod == "Specific")
                                SelectSpecificCategory("Savings");
                            break;
                        case 'D':
                            ClearDepositInput();
                            break;
                        case '*':
                            HandleBackNavigation();
                            break;
                        case '#':
                            button4_Click(this, EventArgs.Empty);
                            break;
                    }
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void ClearDepositInput()
        {
            amountInput = string.Empty;
            txtAmountDisplay.Text = "0.00";
            ClearPendingDepositState();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!TryGetDepositAmount(out decimal amount)) return;

            pendingAllocation = dss.AutoAllocate(amount, GetCurrentCategoryBalances());
            pendingSpecificCategory = null;
            pendingSpecificAmount = 0;
            pendingDepositAmount = amount;
            selectedMethod = "Automated";
            pnlCategorySelection.Visible = false;
            pnlSpecificReview.Visible = false;
            btnConfirm.Visible = true;

            ShowNotification(
                AppNotificationType.Information,
                $"Total Deposit: ₱{amount:F2}\n\nNeeds: ₱{pendingAllocation["Needs"]:F2}\nWants: ₱{pendingAllocation["Wants"]:F2}\nSavings: ₱{pendingAllocation["Savings"]:F2}\n\nClick CONFIRM to save this deposit.");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!TryGetDepositAmount(out decimal amount)) return;

            pendingAllocation = null;
            pendingSpecificAmount = amount;
            pendingDepositAmount = amount;
            selectedMethod = "Specific";
            pnlCategorySelection.Visible = true;
            pnlSpecificReview.Visible = false;
            btnConfirm.Visible = true;
            SelectSpecificCategory(null);
            UpdateSpecificPreview();
        }

        private void button3_Click(object sender, EventArgs e) => HandleBackNavigation();

        private void HandleBackNavigation()
        {
            if (isSaving)
                return;

            // Step back from the selected-category review to the category choices.
            if (pnlSpecificReview.Visible)
            {
                pnlSpecificReview.Visible = false;
                pnlCategorySelection.Visible = true;
                btnConfirm.Visible = true;
                UpdateCategoryButtonStyles();
                return;
            }

            // Step back from category choices to the deposit-method screen.
            if (pnlCategorySelection.Visible)
            {
                pnlCategorySelection.Visible = false;
                pnlSpecificReview.Visible = false;
                selectedMethod = null;
                pendingAllocation = null;
                pendingSpecificCategory = null;
                pendingSpecificAmount = 0;
                pendingDepositAmount = 0;
                lblSpecificDesc.Text = "(Select a specific budget category)";
                UpdateCategoryButtonStyles();
                return;
            }

            // Undo a chosen deposit method without clearing the entered amount.
            if (!string.IsNullOrEmpty(selectedMethod))
            {
                ClearPendingDepositState();
                return;
            }

            // The deposit form is the first screen in this flow; only here return to Dashboard.
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (isSaving) return;
            ClearDepositInput();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (isSaving) return;
            if (string.IsNullOrEmpty(selectedMethod))
            {
                ShowNotification(AppNotificationType.Warning, "Please choose a deposit method (A or B) first.");
                return;
            }

            if (!TryValidatePendingAmount()) return;

            if (selectedMethod == "Automated")
            {
                if (pendingAllocation == null || pendingAllocation.Count == 0)
                {
                    ShowNotification(AppNotificationType.Warning, "No deposit allocation is available.");
                    return;
                }
                ConfirmDeposit(pendingAllocation, $"Total Deposited: ₱{GetPendingTotal():F2}\nNeeds: ₱{pendingAllocation["Needs"]:F2}\nWants: ₱{pendingAllocation["Wants"]:F2}\nSavings: ₱{pendingAllocation["Savings"]:F2}");
            }
            else if (string.IsNullOrEmpty(pendingSpecificCategory) || pendingSpecificAmount <= 0)
            {
                ShowNotification(AppNotificationType.Warning, "Please select a category before confirming the deposit.");
            }
            else
            {
                ConfirmDeposit(new Dictionary<string, decimal> { { pendingSpecificCategory, pendingSpecificAmount } }, $"Total Deposited: ₱{pendingSpecificAmount:F2}\nCategory: {pendingSpecificCategory}");
            }
        }

        private void ConfirmDeposit(Dictionary<string, decimal> allocations, string summary)
        {
            if (!CashAmountValidator.IsValid(pendingDepositAmount))
            {
                ShowNotification(
                    AppNotificationType.Warning,
                    "Invalid deposit amount. Only ₱50, ₱100, ₱200, ₱500, and ₱1,000 bills are accepted.");
                return;
            }

            isSaving = true;
            btnConfirm.Enabled = false;
            string rfidUid = string.Empty;
            string pin = string.Empty;
            try
            {
                using (var authorizationDialog = new AdministratorAuthorizationDialog())
                {
                    if (authorizationDialog.ShowDialog(this) != DialogResult.OK)
                    {
                        ShowNotification(
                            AppNotificationType.Information,
                            "Administrator authorization was cancelled. No deposit was made.");
                        return;
                    }

                    authorizationDialog.TakeCredentials(out rfidUid, out pin);
                }

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            if (!TryVerifyAdministrator(conn, transaction, rfidUid, pin, out int administratorUserId, out string authorizationError))
                            {
                                transaction.Rollback();
                                ShowNotification(AppNotificationType.Warning, authorizationError);
                                return;
                            }

                            pin = string.Empty;

                            // Recalculate automated allocation against locked, current balances.
                            // This prevents a stale preview from overwriting a newer balance.
                            if (selectedMethod == "Automated")
                            {
                                var lockedBalances = GetLockedCategoryBalances(conn, transaction);
                                allocations = dss.AutoAllocate(pendingDepositAmount, lockedBalances);
                                summary = BuildAutomatedAllocationSummary(allocations);
                            }

                            foreach (var allocation in allocations)
                            {
                                if (allocation.Value <= 0)
                                    continue;

                                int categoryId = budgetRepo.GetOrCreateCategoryId(userId, allocation.Key, conn, transaction);
                                const string updateSql = @"
                                    UPDATE budget_categories
                                    SET allocated_amount = allocated_amount + @amount
                                    WHERE user_id = @userId AND bc_id = @categoryId";
                                using (var updateCommand = new MySqlCommand(updateSql, conn, transaction))
                                {
                                    updateCommand.Parameters.AddWithValue("@amount", allocation.Value);
                                    updateCommand.Parameters.AddWithValue("@userId", userId);
                                    updateCommand.Parameters.AddWithValue("@categoryId", categoryId);
                                    int updatedRows = updateCommand.ExecuteNonQuery();
                                    if (updatedRows != 1 && allocation.Value != 0)
                                    {
                                        throw new InvalidOperationException("The deposit category balance could not be updated.");
                                    }
                                }

                                const string sql = @"
                                    INSERT INTO transactions (user_id, category_id, type, amount, authorized_by_user_id)
                                    VALUES (@userId, @categoryId, 'deposit', @amount, @administratorUserId)";
                                using (var cmd = new MySqlCommand(sql, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@userId", userId);
                                    cmd.Parameters.AddWithValue("@categoryId", categoryId);
                                    cmd.Parameters.AddWithValue("@amount", allocation.Value);
                                    cmd.Parameters.AddWithValue("@administratorUserId", administratorUserId);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            SystemActivityLogger.Log(
                                conn,
                                administratorUserId,
                                "DEPOSIT_AUTHORIZED",
                                userId,
                                $"Authorized deposit of ₱{pendingDepositAmount:N2}.",
                                transaction);
                            transaction.Commit();
                        }
                        catch
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch
                            {
                            }

                            throw;
                        }
                    }
                }

                ShowDepositSuccessPrompt(summary);
                ResetPendingDeposit();
            }
            catch (MySqlException)
            {
                ShowNotification(
                    AppNotificationType.Error,
                    "A database error occurred while verifying the administrator or saving the deposit. Please try again.");
            }
            catch (Exception)
            {
                ShowNotification(AppNotificationType.Error, "The deposit could not be saved. Please try again.");
            }
            finally
            {
                rfidUid = string.Empty;
                pin = string.Empty;
                isSaving = false;
                btnConfirm.Enabled = true;
            }
        }

        private void ShowDepositSuccessPrompt(string summary)
        {
            ShowNotification(AppNotificationType.Success, summary);
        }

        private void ShowNotification(AppNotificationType type, string message)
        {
            if (activeNotification != null && !activeNotification.IsDisposed)
                return;

            using (var notification = new AppNotificationForm(type, message))
            {
                activeNotification = notification;
                try
                {
                    notification.ShowDialog(this);
                }
                finally
                {
                    activeNotification = null;
                }
            }
        }

        private bool TryVerifyAdministrator(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string rfidUid,
            string pin,
            out int administratorUserId,
            out string errorMessage)
        {
            administratorUserId = 0;
            errorMessage = "The administrator RFID UID or PIN is invalid.";

            const string sql = @"
                SELECT id, password_hash, role, is_active
                FROM users
                WHERE rfid_uid = @rfidUid
                FOR UPDATE";
            string passwordHash;
            string role;
            bool isActive;
            using (var command = new MySqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@rfidUid", RfidUidNormalizer.Normalize(rfidUid));
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    administratorUserId = reader.GetInt32("id");
                    passwordHash = Convert.ToString(reader["password_hash"]) ?? string.Empty;
                    role = Convert.ToString(reader["role"]) ?? string.Empty;
                    isActive = reader["is_active"] is not DBNull && Convert.ToBoolean(reader["is_active"]);
                }
            }

            if (!BCrypt.Net.BCrypt.Verify(pin, passwordHash))
            {
                administratorUserId = 0;
                return false;
            }

            if (!isActive)
            {
                administratorUserId = 0;
                errorMessage = "This administrator account is inactive and cannot authorize deposits.";
                return false;
            }

            if (!string.Equals(role, "admin", StringComparison.Ordinal))
            {
                administratorUserId = 0;
                errorMessage = "This account is not authorized to approve deposits.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        private Dictionary<string, decimal> GetCurrentCategoryBalances()
        {
            return new Dictionary<string, decimal>
            {
                { "Needs", budgetRepo.GetCategoryBalance(userId, "Needs") },
                { "Wants", budgetRepo.GetCategoryBalance(userId, "Wants") },
                { "Savings", budgetRepo.GetCategoryBalance(userId, "Savings") }
            };
        }

        private Dictionary<string, decimal> GetLockedCategoryBalances(
            MySqlConnection connection,
            MySqlTransaction transaction)
        {
            var balances = new Dictionary<string, decimal>();
            string[] categories = { "Needs", "Wants", "Savings" };

            // Lock category rows in a consistent order for the allocation calculation.
            foreach (string category in categories)
            {
                int categoryId = budgetRepo.GetOrCreateCategoryId(userId, category, connection, transaction);
                const string sql = @"
                    SELECT allocated_amount
                    FROM budget_categories
                    WHERE user_id = @userId AND bc_id = @categoryId
                    FOR UPDATE";

                using (var command = new MySqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@userId", userId);
                    command.Parameters.AddWithValue("@categoryId", categoryId);
                    object result = command.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new InvalidOperationException($"The {category} balance could not be read.");

                    balances[category] = Convert.ToDecimal(result);
                }
            }

            return balances;
        }

        private string BuildAutomatedAllocationSummary(Dictionary<string, decimal> allocations)
        {
            return $"Total Deposited: ₱{allocations.Values.Sum():F2}\n" +
                $"Needs: ₱{allocations["Needs"]:F2}\n" +
                $"Wants: ₱{allocations["Wants"]:F2}\n" +
                $"Savings: ₱{allocations["Savings"]:F2}";
        }

        private bool TryGetDepositAmount(out decimal amount)
        {
            string text = txtAmountDisplay.Text.Replace("P", "").Replace("₱", "").Trim();
            if (decimal.TryParse(text, out amount) && CashAmountValidator.IsValid(amount)) return true;
            amount = 0;
            ShowNotification(
                AppNotificationType.Warning,
                "Invalid deposit amount. Only ₱50, ₱100, ₱200, ₱500, and ₱1,000 bills are accepted.");
            return false;
        }

        private decimal GetPendingTotal()
        {
            decimal total = 0;
            foreach (decimal amount in pendingAllocation.Values) total += amount;
            return total;
        }

        private bool TryValidatePendingAmount()
        {
            if (!TryGetDepositAmount(out decimal currentAmount))
            {
                ClearPendingDepositState();
                return false;
            }

            if (currentAmount == pendingDepositAmount) return true;

            ClearPendingDepositState();
            ShowNotification(
                AppNotificationType.Warning,
                "The deposit amount has changed. Please select the deposit method again.");
            return false;
        }

        public void SelectSpecificCategory(string category)
        {
            if (category != null && category != "Needs" && category != "Wants" && category != "Savings") return;

            pendingSpecificCategory = category;
            UpdateSpecificPreview();
            UpdateCategoryButtonStyles();
            if (category != null && selectedMethod == "Specific")
            {
                lblSpecificReview.Text = $"Deposit amount: ₱{pendingSpecificAmount:F2}\r\nCategory: {pendingSpecificCategory}";
                pnlCategorySelection.Visible = false;
                pnlSpecificReview.Visible = true;
                btnConfirm.Visible = true;
            }
        }

        private void btnChangeCategory_Click(object sender, EventArgs e)
        {
            pnlSpecificReview.Visible = false;
            pnlCategorySelection.Visible = true;
            btnConfirm.Visible = true;
        }

        private void CategoryButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is string category)
            {
                SelectSpecificCategory(category);
            }
        }

        private void UpdateCategoryButtonStyles()
        {
            SetCategoryButtonStyle(btnNeeds, "Needs");
            SetCategoryButtonStyle(btnWants, "Wants");
            SetCategoryButtonStyle(btnSavings, "Savings");
        }

        private void SetCategoryButtonStyle(Button button, string category)
        {
            bool isSelected = pendingSpecificCategory == category;
            button.BackColor = isSelected ? System.Drawing.Color.FromArgb(8, 80, 145) : System.Drawing.Color.WhiteSmoke;
            button.ForeColor = isSelected ? System.Drawing.Color.White : System.Drawing.Color.Black;
            button.FlatAppearance.BorderColor = isSelected ? System.Drawing.Color.FromArgb(8, 80, 145) : System.Drawing.Color.Gray;
        }

        private void UpdateSpecificPreview()
        {
            lblSpecificDesc.Text = pendingSpecificCategory == null
                ? "(Select a category below)"
                : $"{pendingSpecificCategory}: ₱{pendingSpecificAmount:F2}";
        }

        private void ResetPendingDeposit()
        {
            amountInput = string.Empty;
            txtAmountDisplay.Text = "0.00";
            ClearPendingDepositState();
        }

        private void ClearPendingDepositState()
        {
            selectedMethod = null;
            pendingAllocation = null;
            pendingSpecificCategory = null;
            pendingSpecificAmount = 0;
            pendingDepositAmount = 0;
            pnlCategorySelection.Visible = false;
            pnlSpecificReview.Visible = false;
            btnConfirm.Visible = true;
            UpdateCategoryButtonStyles();
            lblSpecificDesc.Text = "(Select a specific budget category)";
        }

        private void txtAmountDisplay_Click(object sender, EventArgs e)
        {

        }

        private void lblAutoDesc_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSpecificDesc_Click(object sender, EventArgs e)
        {

        }

        private void DepositForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlAmountBox_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DepositForm_Resize(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            PositionConfirmButton();
        }

        private void DepositForm_Shown(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            pnlFooter.Visible = true;
            pnlActionBar.Visible = true;
            btnConfirm.Visible = true;
            btnConfirm.BringToFront();
            pnlFooter.PerformLayout();
            pnlActionBar.PerformLayout();
            PositionConfirmButton();
            WriteConfirmButtonDiagnostics();
        }

        private void PositionConfirmButton()
        {
            if (pnlActionBar == null || btnConfirm == null)
                return;

            btnConfirm.Size = new Size(150, 38);
            btnConfirm.Location = new Point(
                Math.Max(0, pnlActionBar.ClientSize.Width - btnConfirm.Width - 24),
                7);
            btnClear.Location = new Point(
                Math.Max(0, (pnlActionBar.ClientSize.Width - btnClear.Width) / 2),
                7);
        }

        private void WriteConfirmButtonDiagnostics()
        {
            Debug.WriteLine(
                $"DepositForm CONFIRM diagnostics: pnlFooter.ClientSize={pnlFooter.ClientSize}; " +
                $"pnlActionBar.ClientSize={pnlActionBar.ClientSize}; " +
                $"btnConfirm.Bounds={btnConfirm.Bounds}; btnConfirm.Visible={btnConfirm.Visible}; " +
                $"btnConfirm.Parent={btnConfirm.Parent?.Name ?? "<none>"}; " +
                $"pnlActionBar.Controls.Contains(btnConfirm)={pnlActionBar.Controls.Contains(btnConfirm)}");
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void DepositForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
            clockTimer.Stop();
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt");
        }

        private void ApplyResponsiveLayout()
        {
            if (pnlAmountBox == null || pnlOptions == null || pnlContent == null)
                return;

            int contentWidth = pnlContent.ClientSize.Width;
            int contentHeight = pnlContent.ClientSize.Height;
            int horizontalMargin = Math.Clamp(contentWidth / 22, 24, 96);
            int contentLeft = Math.Max(24, (contentWidth - pnlAmountBox.Width) / 2);

            lblSectionTitle.Left = (contentWidth - lblSectionTitle.Width) / 2;
            lblSectionTitle.Top = 14;
            label1.Left = (contentWidth - label1.Width) / 2;
            label1.Top = lblSectionTitle.Bottom + 12;
            pnlAmountBox.Left = contentLeft;
            pnlAmountBox.Top = label1.Bottom + 10;
            pnlCategorySelection.Left = Math.Max(24, (contentWidth - pnlCategorySelection.Width) / 2);
            pnlSpecificReview.Left = Math.Max(24, (contentWidth - pnlSpecificReview.Width) / 2);
            lblAmountHint.Left = contentLeft + Math.Max(0, (pnlAmountBox.Width - lblAmountHint.Width) / 2);
            lblAmountHint.Top = pnlAmountBox.Bottom + 4;
            lblChooseMethod.Left = (contentWidth - lblChooseMethod.Width) / 2;
            lblChooseMethod.Top = lblAmountHint.Bottom + 4;

            int ruleMargin = Math.Clamp(contentWidth / 30, 24, 64);
            int ruleGap = Math.Max(20, contentWidth / 60);
            int ruleTop = lblSectionTitle.Top + (lblSectionTitle.Height / 2);
            int leftRuleWidth = Math.Max(0, lblSectionTitle.Left - ruleMargin - ruleGap);
            int rightRuleLeft = lblSectionTitle.Right + ruleGap;
            int rightRuleWidth = Math.Max(0, contentWidth - ruleMargin - rightRuleLeft);
            pnlTitleRuleLeft.Bounds = new Rectangle(ruleMargin, ruleTop, leftRuleWidth, 2);
            pnlTitleRuleRight.Bounds = new Rectangle(rightRuleLeft, ruleTop, rightRuleWidth, 2);
            pnlTitleRuleLeft.Visible = leftRuleWidth >= 16;
            pnlTitleRuleRight.Visible = rightRuleWidth >= 16;

            int spacing = Math.Clamp(contentWidth / 32, 20, 48);
            int optionsWidth = Math.Min(1500, contentWidth - (horizontalMargin * 2));
            int cardWidth = (optionsWidth - spacing) / 2;
            if (cardWidth <= 0)
                return;

            int optionsLeft = Math.Max(0, (contentWidth - optionsWidth) / 2);
            int optionsTop = lblChooseMethod.Bottom + 14;
            int cardHeight = Math.Min(320, Math.Max(200, (contentHeight - optionsTop - 24) / 2));
            pnlOptions.Location = new Point(optionsLeft, optionsTop);
            pnlOptions.Size = new Size(optionsWidth, cardHeight);
            LayoutDepositOption(pnlAuto, lblAutoIndex, lblAutoTitle, lblAutoDesc, 0, cardWidth, cardHeight);
            LayoutDepositOption(pnlSpecific, lblSpecificIndex, lblSpecificTitle, lblSpecificDesc, cardWidth + spacing, cardWidth, cardHeight);

            pnlCategorySelection.Top = pnlOptions.Bottom + 12;
            pnlSpecificReview.Top = pnlOptions.Bottom + 12;
        }

        private void LayoutDepositOption(Panel card, Label badge, Label title, Label description, int left, int width, int height)
        {
            card.Location = new Point(left, 0);
            card.Size = new Size(width, height);

            int padding = Math.Max(20, width / 24);
            int badgeSize = Math.Min(104, Math.Min((int)(width * 0.16), (int)(height * 0.42)));
            int titleHeight = Math.Max(60, (int)(height * 0.3));
            int descriptionHeight = Math.Max(54, (int)(height * 0.27));
            int textGap = Math.Max(10, padding / 3);
            int textBlockHeight = titleHeight + textGap + descriptionHeight;
            int textTop = Math.Max(padding, (height - textBlockHeight) / 2);
            int textLeft = padding + badgeSize + Math.Max(16, padding / 2);
            int textWidth = Math.Max(1, width - textLeft - padding);
            bool badgeDimensionsChanged = badge.Width != badgeSize || badge.Height != badgeSize;

            badge.Location = new Point(padding, textTop + (textBlockHeight - badgeSize) / 2);
            badge.Size = new Size(badgeSize, badgeSize);
            SetDepositFontSize(badge, Math.Clamp(badgeSize * 0.28F, 22F, 28F));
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
            SetDepositFontSize(title, Math.Clamp(width * 0.035F, 20F, 22F));

            description.Location = new Point(textLeft, textTop + titleHeight + textGap);
            description.Size = new Size(textWidth, descriptionHeight);
            SetDepositFontSize(description, Math.Clamp(width * 0.022F, 12F, 14F));
        }

        private void SetDepositFontSize(Label label, float size)
        {
            if (Math.Abs(label.Font.Size - size) < 0.1F)
                return;

            Font previousFont = label.Font;
            label.Font = new Font(previousFont.FontFamily, size, previousFont.Style, previousFont.Unit, previousFont.GdiCharSet, previousFont.GdiVerticalFont);
            previousFont.Dispose();
        }
    }

    public enum AppNotificationType
    {
        Success,
        Error,
        Warning,
        Information
    }

    public sealed class AppNotificationForm : Form
    {
        private static readonly Color Navy = Color.FromArgb(7, 57, 113);
        private static readonly Color LightBlue = Color.FromArgb(220, 235, 255);
        private readonly AppNotificationType notificationType;
        private readonly string message;
        private readonly Panel bodyPanel;
        private readonly Panel bodyContent;
        private readonly Panel iconPanel;
        private readonly Label titleLabel;
        private readonly Label messageLabel;
        private readonly Font appTitleFont;
        private readonly Font appSubtitleFont;
        private readonly Font titleFont;
        private readonly Font messageFont;
        private readonly Font iconFont;
        private readonly Font confirmFont;
        private readonly Font closeFont;

        public AppNotificationForm(AppNotificationType type, string message)
        {
            notificationType = type;
            this.message = message ?? string.Empty;
            Text = GetTitle(type);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ControlBox = false;
            BackColor = Color.White;

            appTitleFont = new Font("Segoe UI", 18F, FontStyle.Bold);
            appSubtitleFont = new Font("Segoe UI", 15F, FontStyle.Regular);
            titleFont = new Font("Segoe UI", 25F, FontStyle.Bold);
            messageFont = new Font("Segoe UI", 17F, FontStyle.Regular);
            iconFont = new Font("Segoe UI Symbol", 56F, FontStyle.Bold);
            confirmFont = new Font("Segoe UI", 19F, FontStyle.Bold);
            closeFont = new Font("Segoe UI", 30F, FontStyle.Regular);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));

            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Navy,
                Margin = Padding.Empty
            };
            var logo = new PictureBox
            {
                Image = Properties.Resources.PLMUN_AND_CITCS_icon,
                Location = new Point(24, 16),
                Size = new Size(66, 66),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            var separator = new Panel
            {
                BackColor = Color.FromArgb(190, 215, 245),
                Location = new Point(108, 16),
                Size = new Size(2, 68)
            };
            var appTitle = new Label
            {
                Text = "SMART CASH DISBURSEMENT",
                ForeColor = Color.White,
                Font = appTitleFont,
                AutoSize = true,
                Location = new Point(132, 17)
            };
            var appSubtitle = new Label
            {
                Text = "BUDGETING MACHINE",
                ForeColor = Color.White,
                Font = appSubtitleFont,
                AutoSize = true,
                Location = new Point(134, 56)
            };
            var closeButton = new Button
            {
                Text = "×",
                Font = closeFont,
                ForeColor = Color.White,
                BackColor = Navy,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(58, 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                DialogResult = DialogResult.Cancel,
                AccessibleName = "Close notification"
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Location = new Point(Width - closeButton.Width - 18, 19);
            closeButton.Click += (_, _) => Close();
            header.Resize += (_, _) => closeButton.Left = header.ClientSize.Width - closeButton.Width - 18;
            header.Controls.Add(logo);
            header.Controls.Add(separator);
            header.Controls.Add(appTitle);
            header.Controls.Add(appSubtitle);
            header.Controls.Add(closeButton);

            bodyPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
                Margin = Padding.Empty
            };
            bodyContent = new Panel { BackColor = Color.White, Location = Point.Empty };
            iconPanel = new Panel
            {
                BackColor = Color.White,
                Size = new Size(148, 148)
            };
            iconPanel.Paint += PaintNotificationIcon;
            var divider = new Panel
            {
                BackColor = Color.FromArgb(7, 57, 113),
                Size = new Size(2, 150)
            };
            titleLabel = new Label
            {
                Text = GetTitle(type),
                ForeColor = GetAccentColor(type),
                Font = titleFont,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            messageLabel = new Label
            {
                Text = this.message,
                ForeColor = Color.FromArgb(16, 31, 57),
                Font = messageFont,
                AutoSize = false,
                TextAlign = ContentAlignment.TopLeft,
                UseMnemonic = false
            };
            bodyContent.Controls.Add(iconPanel);
            bodyContent.Controls.Add(divider);
            bodyContent.Controls.Add(titleLabel);
            bodyContent.Controls.Add(messageLabel);
            bodyPanel.Controls.Add(bodyContent);

            var footer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = LightBlue,
                Margin = Padding.Empty
            };
            var confirmButton = new Button
            {
                Text = "# CONFIRM",
                Size = new Size(330, 64),
                BackColor = Navy,
                ForeColor = Color.White,
                Font = confirmFont,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK,
                AccessibleName = "Confirm notification"
            };
            confirmButton.FlatAppearance.BorderColor = Color.White;
            confirmButton.FlatAppearance.BorderSize = 2;
            confirmButton.Location = new Point((900 - confirmButton.Width) / 2, 23);
            confirmButton.Anchor = AnchorStyles.None;
            footer.Resize += (_, _) => confirmButton.Left = (footer.ClientSize.Width - confirmButton.Width) / 2;
            footer.Controls.Add(confirmButton);
            AcceptButton = confirmButton;
            CancelButton = closeButton;

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(bodyPanel, 0, 1);
            layout.Controls.Add(footer, 0, 2);
            Controls.Add(layout);
            bodyPanel.Resize += (_, _) => LayoutMessageContent();
            Shown += (_, _) => ConfigureForOwnerScreen();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                appTitleFont.Dispose();
                appSubtitleFont.Dispose();
                titleFont.Dispose();
                messageFont.Dispose();
                iconFont.Dispose();
                confirmFont.Dispose();
                closeFont.Dispose();
            }

            base.Dispose(disposing);
        }

        private void ConfigureForOwnerScreen()
        {
            Screen screen = Owner == null ? Screen.PrimaryScreen! : Screen.FromControl(Owner);
            Rectangle workingArea = screen.WorkingArea;
            int dialogWidth = Math.Min(920, Math.Max(560, workingArea.Width - 48));
            int maximumHeight = Math.Max(340, workingArea.Height - 48);
            int textWidth = Math.Max(220, dialogWidth - 300);
            Size measured = TextRenderer.MeasureText(
                message.Length == 0 ? " " : message,
                messageFont,
                new Size(textWidth, 100000),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding);
            int messageContentHeight = Math.Max(220, measured.Height + 120);
            int visibleBodyHeight = Math.Min(messageContentHeight, maximumHeight - 210);
            visibleBodyHeight = Math.Max(130, visibleBodyHeight);
            ClientSize = new Size(dialogWidth, 210 + visibleBodyHeight);
            MaximumSize = Size;
            MinimumSize = Size;

            if (Owner != null)
            {
                Location = new Point(
                    Owner.Left + (Owner.Width - Width) / 2,
                    Owner.Top + (Owner.Height - Height) / 2);
            }

            LayoutMessageContent();
        }

        private void LayoutMessageContent()
        {
            if (bodyPanel == null || bodyContent == null || messageLabel == null)
                return;

            int width = Math.Max(1, bodyPanel.ClientSize.Width);
            if (width <= 1)
                return;

            int contentWidth = Math.Max(1, width - SystemInformation.VerticalScrollBarWidth);
            int iconLeft = 36;
            int dividerLeft = iconLeft + 164;
            int textLeft = dividerLeft + 40;
            int textWidth = Math.Max(1, contentWidth - textLeft - 32);
            Size measured = TextRenderer.MeasureText(
                message.Length == 0 ? " " : message,
                messageFont,
                new Size(textWidth, 100000),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding);
            int labelHeight = Math.Max(messageFont.Height + 4, measured.Height + 4);
            int contentHeight = Math.Max(220, labelHeight + 130);

            bodyContent.Size = new Size(contentWidth, Math.Max(contentHeight, bodyPanel.ClientSize.Height));
            bodyPanel.AutoScrollMinSize = new Size(contentWidth, contentHeight);
            iconPanel.Location = new Point(iconLeft, Math.Max(26, (contentHeight - iconPanel.Height) / 2));
            bodyContent.Controls[1].Location = new Point(dividerLeft, 35);
            titleLabel.Location = new Point(textLeft, 38);
            titleLabel.Size = new Size(textWidth, 54);
            messageLabel.Location = new Point(textLeft, 108);
            messageLabel.Size = new Size(textWidth, labelHeight);
        }

        private void PaintNotificationIcon(object? sender, PaintEventArgs e)
        {
            Color accent = GetAccentColor(notificationType);
            var graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int diameter = Math.Min(iconPanel.Width, iconPanel.Height) - 8;
            var circle = new Rectangle(
                (iconPanel.Width - diameter) / 2,
                (iconPanel.Height - diameter) / 2,
                diameter,
                diameter);
            using (var ringBrush = new SolidBrush(Color.FromArgb(75, accent)))
                graphics.FillEllipse(ringBrush, circle);
            circle.Inflate(-8, -8);
            using (var accentBrush = new SolidBrush(accent))
                graphics.FillEllipse(accentBrush, circle);

            string glyph = notificationType == AppNotificationType.Success ? "✓" :
                notificationType == AppNotificationType.Error ? "×" :
                notificationType == AppNotificationType.Warning ? "!" : "i";
            using (var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            using (var brush = new SolidBrush(Color.White))
                graphics.DrawString(glyph, iconFont, brush, circle, format);
        }

        private static string GetTitle(AppNotificationType type)
        {
            return type switch
            {
                AppNotificationType.Success => "SUCCESS",
                AppNotificationType.Error => "ERROR",
                AppNotificationType.Warning => "WARNING",
                _ => "INFORMATION"
            };
        }

        private static Color GetAccentColor(AppNotificationType type)
        {
            return type switch
            {
                AppNotificationType.Success => Color.FromArgb(18, 132, 68),
                AppNotificationType.Error => Color.FromArgb(190, 45, 50),
                AppNotificationType.Warning => Color.FromArgb(204, 139, 20),
                _ => Color.FromArgb(22, 107, 190)
            };
        }
    }
}
