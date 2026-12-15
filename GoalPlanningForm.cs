
using System;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace SmartCashDisbursementApp
{
    public partial class GoalPlanningForm : Form
    {
        private readonly int userId;
        private readonly BudgetRepository budgetRepo = new BudgetRepository();

        private string selectedCategory;
        private Button selectedCategoryButton;

        private bool saveInProgress;
        private bool enteringTargetDate;
        private bool saveSuccessPrompt;

        private Panel successPopup;

        private string previousCategory;
        private Button previousCategoryButton;

        public GoalPlanningForm(int userId)
        {
            InitializeComponent();

            this.userId = userId;

            lblTitle.Paint += lblTitle_Paint;

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;
            button5.Click += button5_Click;
            button6.Click += button6_Click;

            savedGoalsGrid.CellPainting += savedGoalsGrid_CellPainting;

            ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SelectCategory("Savings", button1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SelectCategory("Wants", button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SelectCategory("Needs", button3);
        }

        private void SelectCategory(string categoryName, Button clickedButton)
        {
            if (selectedCategory != categoryName)
            {
                previousCategory = selectedCategory;
                previousCategoryButton = selectedCategoryButton;
            }

            selectedCategory = categoryName;
            selectedCategoryButton = clickedButton;

            ResetCategoryButton(button1, Color.FromArgb(43, 125, 55));
            ResetCategoryButton(button2, Color.FromArgb(29, 109, 190));
            ResetCategoryButton(button3, Color.FromArgb(239, 124, 9));

            clickedButton.BackColor = clickedButton.ForeColor;
            clickedButton.ForeColor = Color.White;

            lblValidation.Text = "ENTER TARGET AMOUNT";
            lblValidation.ForeColor = Color.FromArgb(43, 125, 55);
        }

        private static void ResetCategoryButton(Button button, Color color)
        {
            button.BackColor = Color.White;
            button.ForeColor = color;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (saveSuccessPrompt)
            {
                ClearForm();
                return;
            }

            if (!enteringTargetDate)
            {
                if (string.IsNullOrEmpty(selectedCategory))
                {
                    ShowValidation("Please select a category (A, B, or C).");
                    return;
                }

                if (!decimal.TryParse(
                    textBox1.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal enteredAmount) || enteredAmount <= 0)
                {
                    ShowValidation("Please enter an amount greater than zero.");
                    return;
                }

                if (enteredAmount % 50m != 0)
                {
                    ShowValidation("Invalid amount. Target amount must be in increments of ₱50.");
                    textBox1.Focus();
                    return;
                }

                enteringTargetDate = true;

                lblValidation.ForeColor = Color.FromArgb(29, 109, 190);
                lblValidation.Text =
                    "ENTER TARGET DATE (YYYYMMDD), THEN PRESS # TO SAVE";

                return;
            }

            SaveGoal();
        }

        private void SaveGoal()
        {
            if (saveInProgress)
                return;

            if (string.IsNullOrEmpty(selectedCategory))
            {
                ShowValidation("Please select a category (A, B, or C).");
                return;
            }

            if (!decimal.TryParse(
                textBox1.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount) || amount <= 0)
            {
                ShowValidation("Please enter an amount greater than zero.");
                textBox1.Focus();
                return;
            }

            if (amount % 50m != 0)
            {
                ShowValidation("Invalid amount. Target amount must be in increments of ₱50.");
                textBox1.Focus();
                return;
            }

            string enteredDate = txtTargetDate.Text.Trim();

            string[] acceptedDateFormats =
            {
                "yyyy-MM-dd",
                "yyyyMMdd"
            };

            if (!DateTime.TryParseExact(
                enteredDate,
                acceptedDateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime targetDate))
            {
                ShowValidation(
                    "Please enter a valid date (YYYYMMDD or YYYY-MM-DD).");

                txtTargetDate.Focus();
                return;
            }

            if (targetDate.Date <= DateTime.Today)
            {
                ShowValidation("Target date must be in the future.");
                txtTargetDate.Focus();
                return;
            }

            saveInProgress = true;
            button5.Enabled = false;

            try
            {
                textBox1.Text = amount.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture);

                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    int categoryId = budgetRepo.GetOrCreateCategoryId(
                        userId,
                        selectedCategory,
                        conn);

                    budgetRepo.SaveGoalAndGetCreated(
                        userId,
                        categoryId,
                        amount,
                        targetDate);
                }

                LoadSavedGoals();

                ClearForm(false);
                ShowGoalSavedPrompt();
            }
            catch (Exception)
            {
                ShowValidation(
                    "The goal could not be saved. Please check the database connection and try again.");
            }
            finally
            {
                saveInProgress = false;
                button5.Enabled = true;
            }
        }

        private void ShowGoalSavedPrompt()
        {
            saveSuccessPrompt = true;

            successPopup = new Panel
            {
                Size = new Size(460, 190),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,

                Location = new Point(
                    (ClientSize.Width - 460) / 2,
                    (ClientSize.Height - 190) / 2)
            };

            Label title = new Label
            {
                Text = "GOAL SAVED SUCCESSFULLY!",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 125, 55),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75
            };

            Label message = new Label
            {
                Text = "Your goal has been saved successfully.",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(40, 40, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            Label instruction = new Label
            {
                Text = "PRESS # TO CONTINUE",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 109, 190),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 55
            };

            successPopup.Controls.Add(instruction);
            successPopup.Controls.Add(message);
            successPopup.Controls.Add(title);

            Controls.Add(successPopup);
            successPopup.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm(bool clearMessage = true)
        {
            if (successPopup != null)
            {
                Controls.Remove(successPopup);
                successPopup.Dispose();
                successPopup = null;
            }

            saveSuccessPrompt = false;
            enteringTargetDate = false;

            selectedCategory = null;
            selectedCategoryButton = null;

            previousCategory = null;
            previousCategoryButton = null;

            textBox1.Clear();
            txtTargetDate.Clear();

            ResetCategoryButton(button1, Color.FromArgb(43, 125, 55));
            ResetCategoryButton(button2, Color.FromArgb(29, 109, 190));
            ResetCategoryButton(button3, Color.FromArgb(239, 124, 9));

            if (clearMessage)
                lblValidation.Text = string.Empty;

            lblValidation.ForeColor = Color.Firebrick;
            lblValidation.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void GoalPlanningForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBox1.Focused || txtTargetDate.Focused)
                return;

            switch (e.KeyCode)
            {
                case Keys.A:
                    SelectCategory("Savings", button1);
                    e.Handled = true;
                    break;

                case Keys.B:
                    SelectCategory("Wants", button2);
                    e.Handled = true;
                    break;

                case Keys.C:
                    SelectCategory("Needs", button3);
                    e.Handled = true;
                    break;
            }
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

                    if (saveSuccessPrompt)
                    {
                        if (key == '#')
                            ClearForm();

                        return;
                    }

                    if (key >= '0' && key <= '9')
                    {
                        AppendKeypadDigit(key);
                    }
                    else
                    {
                        switch (key)
                        {
                            case 'A':
                                SelectCategory("Savings", button1);
                                break;

                            case 'B':
                                SelectCategory("Wants", button2);
                                break;

                            case 'C':
                                SelectCategory("Needs", button3);
                                break;

                            case 'D':
                                ClearForm();
                                break;

                            case '*':
                                UndoLastAction();
                                break;

                            case '#':
                                button5_Click(this, EventArgs.Empty);
                                break;
                        }
                    }
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void AppendKeypadDigit(char digit)
        {
            if (enteringTargetDate)
            {
                string digits = new string(
                    txtTargetDate.Text.Where(char.IsDigit).ToArray());

                if (digits.Length >= 8)
                    return;

                digits += digit;

                txtTargetDate.Text = digits.Length <= 4
                    ? digits
                    : digits.Length <= 6
                        ? digits.Insert(4, "-")
                        : digits.Insert(4, "-").Insert(7, "-");

                txtTargetDate.SelectionStart =
                    txtTargetDate.Text.Length;
            }
            else
            {
                if (textBox1.Text.Length >= 12)
                    return;

                textBox1.Text += digit;
                textBox1.SelectionStart = textBox1.Text.Length;
            }
        }

        private void UndoLastAction()
        {
            if (enteringTargetDate)
            {
                if (!string.IsNullOrEmpty(txtTargetDate.Text))
                {
                    string digits = new string(
                        txtTargetDate.Text.Where(char.IsDigit).ToArray());

                    if (digits.Length > 0)
                        digits = digits.Substring(0, digits.Length - 1);

                    txtTargetDate.Text = digits.Length <= 4
                        ? digits
                        : digits.Length <= 6
                            ? digits.Insert(4, "-")
                            : digits.Insert(4, "-").Insert(7, "-");

                    txtTargetDate.SelectionStart =
                        txtTargetDate.Text.Length;
                }
                else
                {
                    enteringTargetDate = false;
                    lblValidation.Text = "AMOUNT INPUT SELECTED";
                }

                return;
            }

            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Text = textBox1.Text.Substring(
                    0,
                    textBox1.Text.Length - 1);

                return;
            }

            if (previousCategoryButton != null)
            {
                selectedCategory = previousCategory;
                selectedCategoryButton = previousCategoryButton;

                previousCategory = null;
                previousCategoryButton = null;

                ResetCategoryButton(button1, Color.FromArgb(43, 125, 55));
                ResetCategoryButton(button2, Color.FromArgb(29, 109, 190));
                ResetCategoryButton(button3, Color.FromArgb(239, 124, 9));

                selectedCategoryButton.BackColor =
                    selectedCategoryButton.ForeColor;

                selectedCategoryButton.ForeColor = Color.White;

                lblValidation.Text = "PREVIOUS CATEGORY RESTORED";
                return;
            }

            if (selectedCategory != null)
            {
                selectedCategory = null;
                selectedCategoryButton = null;

                ResetCategoryButton(button1, Color.FromArgb(43, 125, 55));
                ResetCategoryButton(button2, Color.FromArgb(29, 109, 190));
                ResetCategoryButton(button3, Color.FromArgb(239, 124, 9));

                lblValidation.Text = "CATEGORY SELECTION UNDONE";
                return;
            }

            button4_Click(this, EventArgs.Empty);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
            base.OnFormClosed(e);
        }

        private void GoalPlanningForm_Load(object sender, EventArgs e)
        {
            txtTargetDate.Clear();

            UpdateClock();
            LoadSavedGoals();

            clockTimer.Start();
        }

        private void LoadSavedGoals()
        {
            try
            {
                var goals = budgetRepo.GetGoalsForUser(userId);

                savedGoalsGrid.Rows.Clear();

                if (goals.Count == 0)
                {
                    savedGoalsGrid.Visible = false;

                    lblNoGoals.Text = "No saved goals yet.";
                    lblNoGoals.Visible = true;

                    return;
                }

                savedGoalsGrid.Visible = true;
                lblNoGoals.Visible = false;

                foreach (SavedGoal goal in goals)
                {
                    decimal progress = goal.ProgressPercentage;
                    decimal remaining = goal.RemainingAmount;

                    string status = GetGoalStatus(goal);

                    int rowIndex = savedGoalsGrid.Rows.Add(
                        goal.CategoryName,
                        FormatCurrency(goal.TargetAmount),
                        FormatCurrency(goal.CurrentBalance),
                        progress,
                        FormatCurrency(remaining),
                        goal.TargetDate.ToString(
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture),
                        status);

                    savedGoalsGrid.Rows[rowIndex]
                        .Cells[3].Style.Format = "0.#'%'";

                    savedGoalsGrid.Rows[rowIndex]
                        .Cells[6].Style.ForeColor =
                        GetStatusColor(status);
                }
            }
            catch (Exception ex)
            {
                savedGoalsGrid.Rows.Clear();
                savedGoalsGrid.Visible = false;

                lblNoGoals.Text =
                    "Goal loading error: " + ex.Message;

                lblNoGoals.Visible = true;
            }
        }

        private static string GetGoalStatus(SavedGoal goal)
        {
            if (goal.IsComplete)
                return "Completed";

            if (goal.IsOverdue(DateTime.Today))
                return "Overdue";

            return "In Progress";
        }

        private static string FormatCurrency(decimal amount)
        {
            return $"₱{amount:N0}";
        }

        private static Color GetStatusColor(string status)
        {
            return status switch
            {
                "Completed" => Color.FromArgb(43, 125, 55),
                "Overdue" => Color.Firebrick,
                _ => Color.FromArgb(29, 109, 190)
            };
        }

        private void lblTitle_Paint(object sender, PaintEventArgs e)
        {
            Size titleSize = TextRenderer.MeasureText(
                lblTitle.Text,
                lblTitle.Font,
                Size.Empty,
                TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine);

            int titleStart =
                (lblTitle.ClientSize.Width - titleSize.Width) / 2;

            int titleEnd = titleStart + titleSize.Width;

            int lineY =
                lblTitle.ClientSize.Height - titleSize.Height / 2;

            const int edgePadding = 24;
            const int titleGap = 14;

            using (var pen = new Pen(
                Color.FromArgb(65, 112, 166), 2F))
            {
                if (titleStart > edgePadding + titleGap)
                {
                    e.Graphics.DrawLine(
                        pen,
                        edgePadding,
                        lineY,
                        titleStart - titleGap,
                        lineY);
                }

                if (titleEnd + titleGap <
                    lblTitle.ClientSize.Width - edgePadding)
                {
                    e.Graphics.DrawLine(
                        pen,
                        titleEnd + titleGap,
                        lineY,
                        lblTitle.ClientSize.Width - edgePadding,
                        lineY);
                }
            }
        }

        private void savedGoalsGrid_CellPainting(
            object sender,
            DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex != 3)
                return;

            if (!decimal.TryParse(
                Convert.ToString(
                    e.Value,
                    CultureInfo.InvariantCulture),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal progress))
                return;

            e.PaintBackground(e.CellBounds, true);

            Rectangle barBounds = new Rectangle(
                e.CellBounds.X + 4,
                e.CellBounds.Y + 7,
                e.CellBounds.Width - 8,
                e.CellBounds.Height - 14);

            using (var backgroundBrush = new SolidBrush(
                Color.FromArgb(232, 238, 245)))
            using (var progressBrush = new SolidBrush(
                Color.FromArgb(43, 125, 55)))
            using (var textBrush = new SolidBrush(
                Color.FromArgb(20, 42, 78)))
            {
                e.Graphics.FillRectangle(
                    backgroundBrush,
                    barBounds);

                int progressWidth = (int)Math.Round(
                    barBounds.Width * progress / 100m);

                if (progressWidth > 0)
                {
                    e.Graphics.FillRectangle(
                        progressBrush,
                        new Rectangle(
                            barBounds.X,
                            barBounds.Y,
                            progressWidth,
                            barBounds.Height));
                }

                string text = $"{progress:0.#}%";

                using (var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    e.Graphics.DrawString(
                        text,
                        e.CellStyle.Font,
                        textBrush,
                        e.CellBounds,
                        format);
                }
            }

            e.Handled = true;
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblDateTime.Text = DateTime.Now.ToString(
                "MMM dd, yyyy | hh:mm tt",
                CultureInfo.InvariantCulture);
        }

        private void GoalPlanningForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            clockTimer.Stop();
        }

        private void GoalPlanningForm_Resize(
            object sender,
            EventArgs e)
        {
            if (pnlContent != null)
            {
                int horizontalPadding = Math.Max(
                    24,
                    (pnlContent.ClientSize.Width - 1200) / 2);

                pnlContent.Padding = new Padding(
                    horizontalPadding, 0,
                    horizontalPadding, 0);
            }

            if (categoryLayout != null)
            {
                int buttonGroupWidth =
                    button1.Width + button2.Width + button3.Width
                    + button1.Margin.Horizontal
                    + button2.Margin.Horizontal
                    + button3.Margin.Horizontal;

                int categoryPadding = Math.Max(
                    0,
                    (categoryLayout.ClientSize.Width -
                    buttonGroupWidth) / 2);

                categoryLayout.Padding = new Padding(
                    categoryPadding, 20,
                    categoryPadding, 20);
            }

            lblDateTime.Location = new Point(
                Math.Max(
                    0,
                    ClientSize.Width - lblDateTime.Width - 24),
                20);
        }

        private void ShowValidation(string message)
        {
            lblValidation.ForeColor = Color.Firebrick;

            lblValidation.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);

            lblValidation.Text = message;
        }

        private void categoryLayout_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private void lblStep1_Click(
            object sender,
            EventArgs e)
        {
        }

        private void lblTitle_Click(
            object sender,
            EventArgs e)
        {
        }
    }
}
