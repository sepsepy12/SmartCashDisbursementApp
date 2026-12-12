using System;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartCashDisbursementApp
{
    public partial class DashboardForm : Form
    {
        private int userId;
        private string fullName;
        private Form? activeModule;
        private readonly Stack<Form> moduleHistory = new();
        private bool replacingModules;
        private bool moduleContentVisible;
        public string Role { get; }
        internal bool IsSigningOut { get; private set; }

        public DashboardForm(int userId, string fullName, string role)
        {
            InitializeComponent();
            this.userId = userId;
            this.fullName = fullName;
            Role = role;
            lblSubtitle.Text = "MAIN MENU - PLEASE SELECT AN OPTION";
            lblWelcome.Text = $"Welcome, {fullName}";
            Resize += DashboardForm_Resize;
            Shown += DashboardForm_Shown;
            ApplyResponsiveLayout();
            UpdateDateTime();
            clockTimer.Start();
        }

        private void btnCashDeposit_Click(object sender, EventArgs e)
        {
            ShowEmbeddedModule(new DepositForm(userId));
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to sign out?",
                "Sign Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                EndSession();
        }

        private void btnCashWithdrawal_Click(object sender, EventArgs e)
        {
            ShowEmbeddedModule(new WithdrawalForm(
                userId,
                EndSession,
                module => ShowEmbeddedModule(module, keepCurrentModule: true),
                ShowDashboardOverview));
        }

        internal void EndSession()
        {
            IsSigningOut = true;
            Close();
        }

        private void ShowEmbeddedModule(Form module, bool keepCurrentModule = false)
        {
            if (keepCurrentModule && activeModule != null)
            {
                activeModule.Hide();
                moduleHistory.Push(activeModule);
            }
            else
            {
                ClearEmbeddedModules();
            }

            activeModule = module;
            module.TopLevel = false;
            module.FormBorderStyle = FormBorderStyle.None;
            module.WindowState = FormWindowState.Normal;
            module.Dock = DockStyle.Fill;
            module.FormClosed += EmbeddedModule_FormClosed;
            pnlMain.Controls.Add(module);
            SetModuleContentVisible(true);
            ApplyResponsiveLayout();
            module.Show();
            module.BringToFront();
        }

        private void EmbeddedModule_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (replacingModules || sender is not Form closedModule)
                return;

            pnlMain.Controls.Remove(closedModule);
            if (ReferenceEquals(activeModule, closedModule))
                activeModule = null;

            if (moduleHistory.Count > 0)
            {
                activeModule = moduleHistory.Pop();
                activeModule.Show();
                activeModule.BringToFront();
                return;
            }

            SetModuleContentVisible(false);
            ApplyResponsiveLayout();
        }

        private void ShowDashboardOverview()
        {
            ClearEmbeddedModules();
            SetModuleContentVisible(false);
            ApplyResponsiveLayout();
        }

        private void ClearEmbeddedModules()
        {
            replacingModules = true;
            try
            {
                var modules = new List<Form>();
                if (activeModule != null)
                    modules.Add(activeModule);
                while (moduleHistory.Count > 0)
                {
                    Form previousModule = moduleHistory.Pop();
                    if (!modules.Contains(previousModule))
                        modules.Add(previousModule);
                }

                activeModule = null;
                foreach (Form module in modules)
                {
                    module.FormClosed -= EmbeddedModule_FormClosed;
                    pnlMain.Controls.Remove(module);
                    if (!module.IsDisposed)
                    {
                        module.Close();
                        module.Dispose();
                    }
                }
            }
            finally
            {
                replacingModules = false;
            }
        }

        private void SetModuleContentVisible(bool visible)
        {
            moduleContentVisible = visible;
            pnlMain.Visible = true;
            pnlCashDeposit.Visible = !visible;
            pnlCashWithdrawal.Visible = !visible;
            pnlBudgeting.Visible = !visible;
            lblTitle.Visible = !visible;
            lblSubtitle.Visible = !visible;
            lblWelcome.Visible = !visible;
            pnlTitleRuleLeft.Visible = !visible;
            pnlTitleRuleRight.Visible = !visible;
        }

        private void btnBudgetingCounseling_Click(object sender, EventArgs e)
        {
            ShowEmbeddedModule(new BudgetingCounselingForm(
                userId,
                module => ShowEmbeddedModule(module, keepCurrentModule: true)));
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
            pnlTitleRuleLeft.Visible = !moduleContentVisible && leftRuleWidth >= 16;
            pnlTitleRuleRight.Visible = !moduleContentVisible && rightRuleWidth >= 16;

            if (moduleContentVisible)
            {
                int moduleTop = pnlHeader.Bottom + 12;
                int moduleHeight = Math.Max(0, pnlFooter.Top - moduleTop - 12);
                pnlMain.Bounds = new Rectangle(24, moduleTop, Math.Max(0, ClientSize.Width - 48), moduleHeight);
                return;
            }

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
            ClearEmbeddedModules();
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
