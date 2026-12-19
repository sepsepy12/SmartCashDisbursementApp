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
            ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
            selectionTitleLabel.Paint += selectionTitleLabel_Paint;
            UpdateDateTime();
            SelectOption('A');
            selectedOption = null;
            UpdateCardStyles();
            footerClockTimer.Start();
        }

        private void selectionTitleLabel_Paint(object? sender, PaintEventArgs e)
        {
            Size titleSize = TextRenderer.MeasureText(selectionTitleLabel.Text, selectionTitleLabel.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int titleStart = (selectionTitleLabel.ClientSize.Width - titleSize.Width) / 2;
            int titleEnd = titleStart + titleSize.Width;
            int lineY = selectionTitleLabel.ClientSize.Height / 2;
            const int edgePadding = 24;
            const int titleGap = 14;

            using (var pen = new Pen(Color.FromArgb(65, 112, 166), 2F))
            {
                if (titleStart > edgePadding + titleGap)
                    e.Graphics.DrawLine(pen, edgePadding, lineY, titleStart - titleGap, lineY);

                if (titleEnd + titleGap < selectionTitleLabel.ClientSize.Width - edgePadding)
                    e.Graphics.DrawLine(pen, titleEnd + titleGap, lineY, selectionTitleLabel.ClientSize.Width - edgePadding, lineY);
            }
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

        private FlowLayoutPanel AddContentCard(string icon, string title, string description, Color accent)
        {
            int cardWidth = GetContentCardWidth();
            var card = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                FlowDirection = FlowDirection.TopDown,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(16),
                Width = cardWidth,
                WrapContents = false
            };

            var header = new Panel
            {
                Height = 32,
                Margin = new Padding(0, 0, 0, 6),
                Width = cardWidth - card.Padding.Horizontal - 4
            };
            var iconLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI Symbol", 17F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(0, 0),
                Size = new Size(32, 30),
                Text = icon,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var titleLabel = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(7, 57, 113),
                Location = new Point(38, 0),
                Size = new Size(Math.Max(100, header.Width - 38), 30),
                Text = title,
                TextAlign = ContentAlignment.MiddleLeft
            };
            header.Controls.Add(iconLabel);
            header.Controls.Add(titleLabel);
            card.Controls.Add(header);
            AddCardText(card, description, Color.FromArgb(69, 82, 98));
            contentCardsPanel.Controls.Add(card);
            return card;
        }

        private void AddCardText(FlowLayoutPanel card, string text, Color? color = null, Font? font = null)
        {
            var label = new Label
            {
                AutoSize = true,
                Font = font ?? new Font("Segoe UI", 10F),
                ForeColor = color ?? Color.FromArgb(69, 82, 98),
                Margin = new Padding(0, 0, 0, 6),
                MaximumSize = new Size(Math.Max(180, card.Width - card.Padding.Horizontal - 4), 0),
                Text = text
            };
            card.Controls.Add(label);
        }

        private int GetContentCardWidth()
        {
            int availableWidth = contentCardsPanel.ClientSize.Width
                - contentCardsPanel.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth
                - 8;
            return Math.Max(280, availableWidth);
        }

        private void contentCardsPanel_Resize(object? sender, EventArgs e)
        {
            if (contentCardsPanel == null) return;
            int width = GetContentCardWidth();
            foreach (Control control in contentCardsPanel.Controls)
            {
                if (control is FlowLayoutPanel card)
                {
                    card.Width = width;
                    if (card.Controls.Count > 0 && card.Controls[0] is Panel header)
                    {
                        header.Width = width - card.Padding.Horizontal - 4;
                        if (header.Controls.Count > 1)
                            header.Controls[1].Width = Math.Max(100, header.Width - 38);
                    }
                    foreach (Control child in card.Controls)
                    {
                        if (child is Label label)
                            label.MaximumSize = new Size(Math.Max(180, width - card.Padding.Horizontal - 4), 0);
                        else if (child is FlowLayoutPanel nestedCard)
                        {
                            int nestedCardWidth = Math.Max(180, width - card.Padding.Horizontal - 4);
                            nestedCard.Width = nestedCardWidth;
                            nestedCard.MinimumSize = new Size(nestedCardWidth, 0);
                            foreach (Control nestedChild in nestedCard.Controls)
                                if (nestedChild is Label nestedLabel)
                                    nestedLabel.MaximumSize = new Size(Math.Max(160, nestedCard.Width - nestedCard.Padding.Horizontal - 4), 0);
                        }
                        else if (child is Panel contentPanel && contentPanel != card.Controls[0])
                            contentPanel.Width = Math.Max(180, width - card.Padding.Horizontal - 4);
                    }
                }
            }
        }

        private void AddPersonalizedPanel(char option)
        {
            var card = AddContentCard("✦", "PERSONALIZED DSS RECOMMENDATIONS", "Recommendations are based on the financial data already loaded for your account.", Color.FromArgb(7, 57, 113));
            if (!counselingAnalysisLoaded)
            {
                AddCardText(card, analysisErrorMessage, Color.FromArgb(120, 83, 0));
                return;
            }
            if (!financialRecordsAvailable)
            {
                AddCardText(card, "No financial records are available yet. Make a deposit to see personalized recommendations based on your financial activity.");
                return;
            }

            CounselingRecommendation[] recommendations = counselingAnalysis!.Recommendations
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
                AddCardText(card, "No recommendations currently require attention in this topic. Continue the habits described above and check back after your financial activity changes.");
                return;
            }

            foreach (CounselingRecommendation recommendation in recommendations)
            {
                (Color foreground, Color background) = GetPriorityColors(recommendation.Priority);
                int itemWidth = GetContentCardWidth() - 42;
                var item = new FlowLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowOnly,
                    BackColor = Color.FromArgb(249, 250, 252),
                    BorderStyle = BorderStyle.FixedSingle,
                    FlowDirection = FlowDirection.TopDown,
                    Margin = new Padding(0, 0, 0, 8),
                    Padding = new Padding(10),
                    MinimumSize = new Size(itemWidth, 0),
                    Width = itemWidth,
                    WrapContents = false
                };
                var priorityLabel = new Label
                {
                    AutoSize = true,
                    BackColor = background,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = foreground,
                    Padding = new Padding(7, 3, 7, 3),
                    Text = $"{recommendation.Priority.ToString().ToUpperInvariant()} PRIORITY"
                };
                item.Controls.Add(priorityLabel);
                AddCardText(item, recommendation.Title, Color.FromArgb(7, 57, 113), new Font("Segoe UI", 10.5F, FontStyle.Bold));
                AddCardText(item, $"Topic: {recommendation.Category}");
                AddCardText(item, recommendation.Message);
                card.Controls.Add(item);
            }
        }

        private static (Color foreground, Color background) GetPriorityColors(CounselingRecommendationPriority priority) => priority switch
        {
            CounselingRecommendationPriority.Critical => (Color.FromArgb(153, 27, 27), Color.FromArgb(254, 226, 226)),
            CounselingRecommendationPriority.High => (Color.FromArgb(154, 52, 18), Color.FromArgb(255, 237, 213)),
            CounselingRecommendationPriority.Medium => (Color.FromArgb(120, 83, 0), Color.FromArgb(254, 249, 195)),
            _ => (Color.FromArgb(49, 80, 107), Color.FromArgb(226, 236, 245))
        };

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
                contentView.Padding = new Padding(contentPadding, 18, contentPadding, 18);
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
                'A' => "A — PERSONALIZED DSS RECOMMENDATIONS",
                'B' => "B — PERSONALIZED DSS RECOMMENDATIONS",
                'C' => "C — PERSONALIZED DSS RECOMMENDATIONS",
                _ => "D — CONTACT INFO"
            };
            contentCardsPanel.SuspendLayout();
            contentCardsPanel.Controls.Clear();
            switch (option)
            {
                case 'A': BuildBudgetingContent(); break;
                case 'B': BuildSavingContent(); break;
                case 'C': BuildSpendingContent(); break;
                default: BuildContactContent(); break;
            }
            contentCardsPanel_Resize(contentCardsPanel, EventArgs.Empty);
            contentCardsPanel.ResumeLayout(true);
            selectionView.Visible = false;
            contentView.Visible = true;
            confirmButton.Visible = false;
            backButton.Visible = false;
            contentBackButton.Visible = true;
        }

        private void BuildBudgetingContent()
        {
            AddPersonalizedPanel('A');
        }

        private void BuildContactContent()
        {
            AddContentCard("▣", "School", "Pamantasan ng Lungsod ng Muntinlupa", Color.FromArgb(7, 57, 113));
            AddContentCard("✉", "Email addresses", "inesraymon_bsit@plmun.edu.ph, mangaojosephjhon_bsit@plmun.edu.ph, delatorreandrew_bsit@plmun.edu.ph", Color.FromArgb(7, 57, 113));
            AddContentCard("☎", "Contact numbers", " Mobile: 09910153884", Color.FromArgb(7, 57, 113));
            AddContentCard("ⓘ", "Available assistance", "Financial guidance can help you understand your options and make a plan when managing money feels difficult. You can seek guidance if you are having trouble managing your budget, controlling expenses, or reaching savings goals. Discussing your situation can help identify practical next steps.", Color.FromArgb(34, 139, 94));

            var supportCard = AddContentCard("ⓘ", "Support information", "No official contact details are configured in this application. Do not rely on unverified contact information.", Color.FromArgb(230, 126, 34));
            AddCardText(supportCard, "Contact information is currently unavailable. Please coordinate with the appropriate project administrator or designated support personnel for assistance.");
            AddCardText(supportCard, "Consider asking for guidance if you have difficulty managing monthly expenses, frequently run out of budget before the next deposit, find it difficult to maintain savings, are unsure how to allocate money among budget categories, or have difficulty controlling unnecessary spending.");
            AddCardText(supportCard, "Seeking guidance when experiencing budgeting difficulties can help you understand your financial situation and make better financial decisions.");
        }

        private void BuildSavingContent()
        {
            AddPersonalizedPanel('B');
        }

        private void BuildSpendingContent()
        {
            AddPersonalizedPanel('C');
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

        private void CounselingHub_Resources_FormClosed(object? sender, FormClosedEventArgs e)
        {
            footerClockTimer.Stop();
            ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
        }

        private void footerClockTimer_Tick(object? sender, EventArgs e) => UpdateDateTime();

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

        private void Keypad_KeyPressed(char key)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed || !Visible || !Enabled)
                        return;

                    if (contentView.Visible)
                    {
                        if (key == '*')
                            contentBackButton.PerformClick();
                        return;
                    }

                    if (key >= 'A' && key <= 'D')
                        SelectOption(key);
                    else if (key == '#' && confirmButton.Visible && confirmButton.Enabled)
                        confirmButton.PerformClick();
                    else if (key == '*')
                        backButton.PerformClick();
                }));
            }
            catch (InvalidOperationException) { }
        }

        private void UpdateDateTime() => dateTimeLabel.Text = DateTime.Now.ToString("MMM d, yyyy | h:mm tt");
    }
}
