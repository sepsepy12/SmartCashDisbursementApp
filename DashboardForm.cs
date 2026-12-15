using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
    public partial class DashboardForm : Form
    {
        private int userId;
        private string fullName;
        public string Role { get; }
        internal bool IsSigningOut { get; private set; }
        private Form? signOutPrompt;

        public DashboardForm(int userId, string fullName, string role)
        {
            InitializeComponent();
            this.userId = userId;
            this.fullName = fullName;
            Role = role;
            ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
            FormClosed += (_, _) => ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
            lblSubtitle.Text = "MAIN MENU - PLEASE SELECT AN OPTION";
            lblWelcome.Text = $"Welcome, {fullName}";
            Resize += DashboardForm_Resize;
            Shown += DashboardForm_Shown;
            ApplyResponsiveLayout();
            UpdateDateTime();
            clockTimer.Start();
        }

        private void Keypad_KeyPressed(char key)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(new Action(() =>
                {
                    // While the sign-out prompt is open, * means YES and # means NO.
                    if (signOutPrompt != null && !signOutPrompt.IsDisposed)
                    {
                        if (key == '*')
                            signOutPrompt.DialogResult = DialogResult.Yes;
                        else if (key == '#')
                            signOutPrompt.DialogResult = DialogResult.No;

                        return;
                    }

                    // Parent dashboards remain alive while child pages are displayed.
                    if (IsDisposed || !Visible)
                        return;

                    switch (key)
                    {
                        case 'A':
                            btnCashDeposit_Click(this, EventArgs.Empty);
                            break;
                        case 'B':
                            btnCashWithdrawal_Click(this, EventArgs.Empty);
                            break;
                        case 'C':
                            btnBudgetingCounseling_Click(this, EventArgs.Empty);
                            break;
                        case 'D':
                            btnSignOut_Click(this, EventArgs.Empty);
                            break;
                    }
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnCashDeposit_Click(object sender, EventArgs e)
        {
            this.Hide();
            var deposit = new DepositForm(userId);
            deposit.FormClosed += (s, args) => this.Show();
            deposit.Show();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            using var prompt = new Form
            {
                Text = "Confirm Sign Out",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(420, 190),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };

            var message = new Label
            {
                Text = "Are you sure you want to sign out?",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(20, 25),
                Size = new Size(380, 45)
            };

            var choices = new Label
            {
                Text = "*  YES                         #  NO",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(20, 85),
                Size = new Size(380, 35)
            };

            var yesButton = new Button
            {
                Text = "* YES",
                DialogResult = DialogResult.Yes,
                Location = new Point(90, 140),
                Size = new Size(100, 32)
            };

            var noButton = new Button
            {
                Text = "# NO",
                DialogResult = DialogResult.No,
                Location = new Point(230, 140),
                Size = new Size(100, 32)
            };

            prompt.Controls.AddRange(new Control[] { message, choices, yesButton, noButton });
            prompt.AcceptButton = yesButton;
            prompt.CancelButton = noButton;
            signOutPrompt = prompt;

            DialogResult result;
            try
            {
                result = prompt.ShowDialog(this);
            }
            finally
            {
                signOutPrompt = null;
            }

            if (result == DialogResult.Yes)
                EndSession();
        }

        private void btnCashWithdrawal_Click(object sender, EventArgs e)
        {
            this.Hide();
            var withdraw = new WithdrawalForm(userId, EndSession);
            withdraw.FormClosed += (s, args) => this.Show();
            withdraw.Show();
        }

        internal void EndSession()
        {
            IsSigningOut = true;
            Close();
        }

        private void btnBudgetingCounseling_Click(object sender, EventArgs e)
        {
            this.Hide();
            var counseling = new BudgetingCounselingForm(userId);
            counseling.FormClosed += (s, args) => this.Show();
            counseling.Show();
        }

        private void pnlOptionA_Paint(object sender, PaintEventArgs e)
        {
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
        }

        private void DashboardForm_Resize(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void DashboardForm_Shown(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (pnlMain == null || lblTitle == null || lblSubtitle == null || lblWelcome == null || pnlHeader == null || pnlFooter == null)
                return;

            lblTitle.Left = (ClientSize.Width - lblTitle.Width) / 2;
            lblTitle.Top = pnlHeader.Bottom + 14;
            lblSubtitle.Left = (ClientSize.Width - lblSubtitle.Width) / 2;
            lblSubtitle.Top = lblTitle.Bottom + 8;
            lblWelcome.Left = (ClientSize.Width - lblWelcome.Width) / 2;
            lblWelcome.Top = lblSubtitle.Bottom + 6;

            int ruleMargin = Math.Clamp(ClientSize.Width / 30, 24, 64);
            int ruleGap = Math.Max(20, ClientSize.Width / 60);
            int ruleTop = lblTitle.Top + (lblTitle.Height / 2);
            int leftRuleWidth = Math.Max(0, lblTitle.Left - ruleMargin - ruleGap);
            int rightRuleLeft = lblTitle.Right + ruleGap;
            int rightRuleWidth = Math.Max(0, ClientSize.Width - ruleMargin - rightRuleLeft);
            pnlTitleRuleLeft.Bounds = new Rectangle(ruleMargin, ruleTop, leftRuleWidth, 2);
            pnlTitleRuleRight.Bounds = new Rectangle(rightRuleLeft, ruleTop, rightRuleWidth, 2);
            pnlTitleRuleLeft.Visible = leftRuleWidth >= 16;
            pnlTitleRuleRight.Visible = rightRuleWidth >= 16;

            int horizontalMargin = Math.Clamp(ClientSize.Width / 22, 24, 96);
            int spacing = Math.Clamp(ClientSize.Width / 32, 20, 48);
            int cardWidth = Math.Min(520, (ClientSize.Width - (horizontalMargin * 2) - (spacing * 2)) / 3);
            if (cardWidth <= 0)
                return;

            int contentTop = pnlHeader.Bottom;
            int contentBottom = pnlFooter.Top;
            int contentHeight = Math.Max(0, contentBottom - contentTop);
            int cardHeight = Math.Min(360, Math.Max(220, contentHeight / 2));
            int groupWidth = (cardWidth * 3) + (spacing * 2);

            pnlMain.Size = new Size(groupWidth, cardHeight);
            pnlMain.Left = Math.Max(0, (ClientSize.Width - groupWidth) / 2);
            pnlMain.Top = contentTop + Math.Max(0, (contentHeight - cardHeight) / 2);

            LayoutCard(pnlCashDeposit, lblAIndex, lblAName, lblCashDepositAssistance, 0, cardWidth, cardHeight, 22F);
            LayoutCard(pnlCashWithdrawal, lblBIndex, lblBName, null, cardWidth + spacing, cardWidth, cardHeight, 22F);
            LayoutCard(pnlBudgeting, lblCIndex, lblCName, null, (cardWidth + spacing) * 2, cardWidth, cardHeight, 22F);
        }

        private void LayoutCard(Panel card, Label badge, Label name, Label? assistance, int left, int width, int height, float fontSize)
        {
            card.Location = new Point(left, 0);
            card.Size = new Size(width, height);

            int padding = Math.Max(14, width / 22);
            int badgeSize = Math.Min(96, Math.Min((int)(width * 0.22), (int)(height * 0.28)));
            int rowHeight = Math.Max(badgeSize, (int)Math.Ceiling(fontSize * 2.4));
            int assistanceHeight = Math.Max(20, (int)(height * 0.07));
            int contentHeight = Math.Max(rowHeight, height - (padding * 2) - assistanceHeight);
            int rowTop = padding + Math.Max(0, (contentHeight - rowHeight) / 2);
            int textGap = Math.Max(12, padding / 2);
            float badgeFontSize = Math.Clamp(badgeSize * 0.28F, 22F, 28F);
            bool badgeDimensionsChanged = badge.Width != badgeSize || badge.Height != badgeSize;

            badge.Location = new Point(padding, rowTop + (rowHeight - badgeSize) / 2);
            badge.Size = new Size(badgeSize, badgeSize);
            SetFontSize(badge, badgeFontSize);
            if (badgeDimensionsChanged)
            {
                badge.Region?.Dispose();
                using (var badgePath = new GraphicsPath())
                {
                    badgePath.AddEllipse(0, 0, badgeSize, badgeSize);
                    badge.Region = new Region(badgePath);
                }
            }

            int nameLeft = padding + badgeSize + textGap;
            int nameWidth = Math.Max(1, width - nameLeft - padding);
            name.Location = new Point(nameLeft, rowTop);
            name.Size = new Size(nameWidth, rowHeight);
            SetFontSize(name, Math.Clamp(width * 0.055F, fontSize - 2F, fontSize));

            if (assistance != null)
            {
                assistance.Location = new Point(nameLeft, rowTop + rowHeight + Math.Max(2, padding / 4));
                assistance.Size = new Size(nameWidth, assistanceHeight);
            }
        }

        private void SetFontSize(Label label, float size)
        {
            if (Math.Abs(label.Font.Size - size) < 0.1F)
                return;

            Font previousFont = label.Font;
            label.Font = new Font(previousFont.FontFamily, size, previousFont.Style, previousFont.Unit, previousFont.GdiCharSet, previousFont.GdiVerticalFont);
            previousFont.Dispose();
        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            clockTimer.Stop();
        }

        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy | hh:mm tt");
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }
    }
}