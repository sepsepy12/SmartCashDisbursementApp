using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
    public partial class CounselingHub_Resources : Form
    {
        private readonly int userId;
        private readonly BudgetRepository budgetRepository = new BudgetRepository();
        private CounselingAnalysis? counselingAnalysis;
        private bool counselingAnalysisLoaded;
        private bool financialRecordsAvailable;
        private string analysisErrorMessage = "Personalized financial recommendations are still loading.";
        private char? selectedOption;

        public CounselingHub_Resources(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            UpdateDateTime();
            SelectOption('A');
            selectedOption = null;
            UpdateCardStyles();
            footerClockTimer.Start();
        }

        public void SelectOption(char option)
        {
            option = char.ToUpperInvariant(option);
            if (option < 'A' || option > 'D') return;
            selectedOption = option;
            UpdateCardStyles();
        }

        private void AddCardClickHandlers(Control control)
        {
            control.Click += card_Click;
            foreach (Control child in control.Controls) AddCardClickHandlers(child);
        }

        private void card_Click(object? sender, EventArgs e)
        {
            var control = sender as Control;
            while (control != null && control.Tag is not char) control = control.Parent;
            if (control?.Tag is char option) SelectOption(option);
        }

        private void UpdateCardStyles()
        {
            foreach (Control control in cardsPanel.Controls)
            {
                if (control is Panel card && card.Tag is char option)
                {
                    card.BackColor = selectedOption == option ? Color.FromArgb(225, 237, 255) : Color.White;
                    card.BorderStyle = selectedOption == option ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
                }
            }
        }

        private void ResizeCards()
        {
            if (cardsPanel == null) return;
            int availableWidth = cardsPanel.ClientSize.Width;
            int width = Math.Min(520, Math.Max(240, (availableWidth - 40) / 2));
            int cardHeight = width < 300 ? 240 : 180;
            int horizontalPadding = Math.Max(0, (availableWidth - (width * 2) - 40) / 2);
            cardsPanel.Padding = new Padding(horizontalPadding, 14, horizontalPadding, 14);
            foreach (Control card in cardsPanel.Controls)
            {
                card.Width = width;
                card.Height = cardHeight;
            }

            if (contentView != null)
            {
                int contentPadding = Math.Max(48, (contentView.ClientSize.Width - 1400) / 2);
                contentView.Padding = new Padding(contentPadding, 26, contentPadding, 26);
            }
        }

        private void confirmButton_Click(object? sender, EventArgs e)
        {
            if (!selectedOption.HasValue)
            {
                MessageBox.Show("Please select an option before continuing.", "Counseling Hub", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ShowContent(selectedOption.Value);
        }

        private void ShowContent(char option)
        {
            contentTitleLabel.Text = option switch
            {
                'A' => "A — BUDGETING TIPS",
                'B' => "B — SAVING TIPS",
                'C' => "C — SPENDING ADVICE",
                _ => "D — CONTACT INFO"
            };
            contentTextBox.Text = option switch
            {
                'A' => """
                    A budget is a plan for how you will use the money you receive. It helps you understand where your money goes, make informed choices, and keep spending aligned with your priorities.

                    A. UNDERSTANDING BUDGETING
                    A budget compares your income with your planned expenses and savings. Planning ahead can help you cover important costs, avoid overspending, and prepare for future needs.

                    B. APPLY THE 50/30/20 BUDGETING RULE
                    The 50/30/20 rule is a general guide: about 50% for needs, 30% for wants, and 20% for savings. Adjust it to your circumstances and actual expenses; it is not a mandatory rule.

                    Example for a ₱10,000 deposit:
                    • Needs — ₱5,000 (50%) for essentials such as food, transportation, and utilities.
                    • Wants — ₱3,000 (30%) for non-essential expenses such as entertainment and personal purchases.
                    • Savings — ₱2,000 (20%) for future goals and emergencies.

                    C. PRIORITIZE ESSENTIAL EXPENSES
                    Plan for necessary expenses such as food, transportation, and utilities before spending on non-essential items. This helps protect the money needed for everyday needs.

                    D. TRACK INCOME AND EXPENSES
                    Record deposits and withdrawals and regularly review the remaining balance in each category. Keeping track helps you notice changes early and make adjustments before a balance runs low.

                    E. SET REALISTIC SPENDING LIMITS
                    Choose a spending limit for each category based on your income and essential costs. A realistic limit makes it easier to follow your plan and avoid spending more than you intended.

                    PRACTICAL RECOMMENDATION
                    Create a budget before spending your money. Always prioritize essential expenses and regularly review your remaining balances to avoid overspending.
                    """,
                'B' => BuildSavingAdvice(),
                'C' => BuildSpendingAdvice(),
                _ => """
                    Financial guidance can help you understand your options and make a plan when managing money feels difficult.

                    A. PURPOSE OF FINANCIAL ASSISTANCE
                    You can seek guidance if you are having trouble managing your budget, controlling expenses, or reaching your savings goals. Discussing your situation may help you identify practical next steps.

                    B. WHEN TO SEEK ASSISTANCE
                    Consider asking for guidance if you:
                    • Have difficulty managing monthly expenses.
                    • Frequently run out of budget before the next deposit.
                    • Find it difficult to maintain savings.
                    • Are unsure how to allocate money among budget categories.
                    • Have difficulty controlling unnecessary spending.

                    C. AVAILABLE SUPPORT INFORMATION
                    No official contact details are configured in this application. Do not rely on unverified contact information.

                    D. CONTACT INFORMATION AVAILABILITY
                    Contact information is currently unavailable. Please coordinate with the appropriate project administrator or designated support personnel for assistance.

                    PRACTICAL RECOMMENDATION
                    Seeking guidance when experiencing budgeting difficulties can help you understand your financial situation and make better financial decisions.
                    """
            };
            if (option != 'D')
            {
                contentTextBox.AppendText("\r\n\r\nPERSONALIZED DSS RECOMMENDATIONS\r\n");
                contentTextBox.AppendText(counselingAnalysisLoaded
                    ? !financialRecordsAvailable
                        ? "No financial records are available yet. Make a deposit to see personalized recommendations based on your financial activity."
                        : string.Empty
                    : analysisErrorMessage);
                if (counselingAnalysisLoaded && financialRecordsAvailable)
                    AppendRecommendations(option);
            }
            selectionView.Visible = false;
            contentView.Visible = true;
            confirmButton.Visible = false;
            backButton.Visible = false;
            contentBackButton.Visible = true;
        }

        private void AppendRecommendations(char option)
        {
            var recommendations = counselingAnalysis!.Recommendations
                .Where(recommendation => option switch
                {
                    'A' => recommendation.Type == CounselingRecommendationType.BudgetStatus
                        && !string.Equals(recommendation.Category, "Savings", StringComparison.OrdinalIgnoreCase),
                    'B' => recommendation.Type == CounselingRecommendationType.SavingsGoal
                        || (recommendation.Type == CounselingRecommendationType.BudgetStatus
                            && string.Equals(recommendation.Category, "Savings", StringComparison.OrdinalIgnoreCase)),
                    _ => recommendation.Type == CounselingRecommendationType.SpendingPattern
                })
                .ToArray();
            if (recommendations.Length == 0)
            {
                contentTextBox.AppendText("No recommendations currently require attention in this topic. Continue the habits described above and check back after your financial activity changes.");
                return;
            }

            foreach (CounselingRecommendation recommendation in recommendations)
            {
                contentTextBox.AppendText(Environment.NewLine);
                AppendPriorityLabel(recommendation.Priority);
                contentTextBox.AppendText($" {recommendation.Title}{Environment.NewLine}");
                contentTextBox.AppendText($"Topic: {recommendation.Category}{Environment.NewLine}{recommendation.Message}{Environment.NewLine}");
            }
        }

        private void AppendPriorityLabel(CounselingRecommendationPriority priority)
        {
            (Color foreground, Color background) = priority switch
            {
                CounselingRecommendationPriority.Critical => (Color.FromArgb(153, 27, 27), Color.FromArgb(254, 226, 226)),
                CounselingRecommendationPriority.High => (Color.FromArgb(154, 52, 18), Color.FromArgb(255, 237, 213)),
                CounselingRecommendationPriority.Medium => (Color.FromArgb(120, 83, 0), Color.FromArgb(254, 249, 195)),
                _ => (Color.FromArgb(49, 80, 107), Color.FromArgb(226, 236, 245))
            };
            string label = $"{priority.ToString().ToUpperInvariant()} PRIORITY";
            int labelStart = contentTextBox.TextLength;
            contentTextBox.AppendText(label);
            contentTextBox.Select(labelStart, label.Length);
            contentTextBox.SelectionColor = foreground;
            contentTextBox.SelectionBackColor = background;
            contentTextBox.SelectionStart = contentTextBox.TextLength;
            contentTextBox.SelectionLength = 0;
            contentTextBox.SelectionColor = contentTextBox.ForeColor;
            contentTextBox.SelectionBackColor = contentTextBox.BackColor;
            contentTextBox.AppendText(Environment.NewLine);
        }

        private string BuildSavingAdvice()
        {
            return """
                Saving regularly can help you prepare for planned expenses, emergencies, and future goals. Choose an amount you can sustain and make saving part of your budget.

                A. SET CLEAR SAVINGS GOALS
                Decide what you are saving for, set a specific target amount, and choose a realistic deadline. A clear goal makes it easier to plan how much to contribute and track your progress.

                B. SAVE CONSISTENTLY
                Set aside a portion of every deposit rather than waiting to see whether money is left over. Even small, regular contributions can build over time.

                C. BUILD AN EMERGENCY FUND
                Keep money available for unexpected expenses, such as an urgent repair or an unplanned essential cost. An emergency fund can reduce the need to disrupt other goals when surprises occur.

                D. AVOID UNNECESSARY PURCHASES
                Before buying non-essential items, consider whether the purchase fits your priorities. Reducing some optional spending can free money for your savings goals.

                E. MONITOR SAVINGS PROGRESS
                Review your savings balance and compare it with your target regularly. If your circumstances change, adjust the contribution or deadline to keep the goal realistic.

                PRACTICAL RECOMMENDATION
                Develop a consistent savings habit, even if you can only save a small amount. Regular contributions can gradually help you achieve your financial goals.
                """;
        }

        private string BuildSpendingAdvice()
        {
            return """
                Responsible spending means making choices that fit your priorities and available budget. Checking your balances and reviewing purchases can help you manage expenses.

                A. UNDERSTAND NEEDS AND WANTS
                Needs are essential purchases, such as food, transportation, and utilities. Wants are non-essential purchases, such as entertainment or optional personal items. Consider which type an expense is before using your budget.

                B. AVOID IMPULSE BUYING
                Pause before making an unplanned purchase. Give yourself time to decide whether you need the item, whether it fits your budget, and whether the money has a higher-priority use.

                C. MONITOR CATEGORY BALANCES
                Check your available Needs, Wants, and Savings balances before spending. A quick review can help you avoid withdrawing money that is already reserved for another purpose.

                D. MANAGE INSUFFICIENT BUDGET BALANCES
                If a category does not have enough money, consider reducing the expense, postponing the purchase, or adding funds to the category if your budget allows.

                Example:
                If your Wants balance is ₱300 and you want to withdraw ₱500, your available balance is insufficient. Consider reducing the withdrawal to ₱300 or less, postponing the purchase, or depositing additional funds into the Wants category.

                E. REVIEW SPENDING HABITS
                Examine your transaction history regularly to see where your money goes. Look for optional expenses you could reduce and use what you learn to update your budget.

                F. MAKE BETTER FINANCIAL DECISIONS
                Spend within the available category balance and avoid unnecessary withdrawals. If your priorities change, review your budget first rather than relying on money assigned to another purpose.

                PRACTICAL RECOMMENDATION
                Before making a purchase, check your available category balance and consider whether the expense is necessary. Avoid spending more than your allocated budget.
                """;
        }

        private void contentBackButton_Click(object? sender, EventArgs e)
        {
            contentView.Visible = false;
            selectionView.Visible = true;
            confirmButton.Visible = true;
            backButton.Visible = true;
            contentBackButton.Visible = false;
        }

        private void backButton_Click(object? sender, EventArgs e) => Close();

        private async void CounselingHub_Resources_Shown(object? sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            Bounds = Screen.FromControl(this).Bounds;
            selectionSubtitleLabel.Text = "Loading your balances, savings goals, and recent transactions...";
            confirmButton.Enabled = false;

            DateTime periodStart = DateTime.Today.AddDays(-13);
            DateTime periodEnd = DateTime.Today.AddDays(1);
            try
            {
                var analysis = await Task.Run(() =>
                {
                    var categories = budgetRepository.GetCategoriesForUser(userId);
                    var goals = budgetRepository.GetGoalsForUser(userId);
                    var transactions = budgetRepository.GetTransactionsForPeriod(userId, periodStart, periodEnd);
                    bool hasFinancialRecords = categories.Count > 0 || goals.Count > 0 || transactions.Count > 0;
                    return (hasFinancialRecords, analysis: hasFinancialRecords
                        ? new DecisionSupportSystem().AnalyzeCounselingData(categories, goals, transactions, periodStart, periodEnd)
                        : new CounselingAnalysis());
                });

                if (IsDisposed || Disposing) return;
                counselingAnalysis = analysis.analysis;
                financialRecordsAvailable = analysis.hasFinancialRecords;
                counselingAnalysisLoaded = true;
                selectionSubtitleLabel.Text = financialRecordsAvailable
                    ? "Your personalized recommendations are ready. Choose a topic to review them."
                    : "No financial records are available yet. Make a deposit to receive personalized recommendations.";
            }
            catch (Exception)
            {
                if (IsDisposed || Disposing) return;
                counselingAnalysis = null;
                counselingAnalysisLoaded = false;
                financialRecordsAvailable = false;
                analysisErrorMessage = "Personalized recommendations could not be loaded. Please check the database connection and reopen the Counseling Hub.";
                selectionSubtitleLabel.Text = analysisErrorMessage;
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                    confirmButton.Enabled = true;
            }
        }

        private void CounselingHub_Resources_FormClosed(object? sender, FormClosedEventArgs e) => footerClockTimer.Stop();

        private void CounselingHub_Resources_KeyDown(object? sender, KeyEventArgs e)
        {
            if (contentView.Visible)
            {
                if (e.KeyCode == Keys.Escape) contentBackButton.PerformClick();
                return;
            }
            if (e.KeyCode is Keys.A or Keys.B or Keys.C or Keys.D) SelectOption((char)('A' + (e.KeyCode - Keys.A)));
            else if (e.KeyCode == Keys.Enter) confirmButton.PerformClick();
            else if (e.KeyCode == Keys.Escape) backButton.PerformClick();
        }

        private void UpdateDateTime() => dateTimeLabel.Text = DateTime.Now.ToString("MMM d, yyyy | h:mm tt");
    }
}
