using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SmartCashDisbursementApp
{
	public partial class TransactionHistoryForm : Form
	{
		private readonly int userId;
		private DataTable rawTransactions = new DataTable();
		private string idColumn;
		private string dateColumn;
		private string typeColumn;
		private string amountColumn;
		private const string CategoryColumn = "joined_category_name";

		public TransactionHistoryForm(int userId)
		{
			InitializeComponent();
			this.userId = userId;
			dateTimeLabel.Text = DateTime.Now.ToString("MMM d, yyyy | h:mm tt");
			Resize += TransactionHistoryForm_Resize;
			ArduinoRfidReader.Shared.KeyPressed += Keypad_KeyPressed;
			FormClosed += (_, _) => ArduinoRfidReader.Shared.KeyPressed -= Keypad_KeyPressed;
			ApplyResponsiveLayout();
			LoadTransactions();
		}

		private void LoadTransactions()
		{
			try
			{
				using (var conn = DatabaseHelper.GetConnection())
				{
					conn.Open();
					const string sql = @"
						SELECT t.*, bc.category_name AS joined_category_name
						FROM transactions t
						LEFT JOIN budget_categories bc
							ON bc.bc_id = t.category_id
						   AND bc.user_id = @userId
						WHERE t.user_id = @userId";

					using (var cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@userId", userId);
						using (var reader = cmd.ExecuteReader())
						{
							rawTransactions = new DataTable();
							rawTransactions.Load(reader);
						}
					}
				}

				DetectColumns();
				PopulateCategoryFilter();
				ApplyFilters();
			}
			catch (Exception)
			{
				rawTransactions = new DataTable();
				transactionGrid.Rows.Clear();
				transactionGrid.Columns.Clear();
				lblEmpty.Text = "Transaction history could not be loaded. Please try again.";
				lblEmpty.Visible = true;
				MessageBox.Show(
					"Transaction history could not be loaded. Please try again.",
					"History Error",
					MessageBoxButtons.OK,
					MessageBoxIcon.Error);
			}
		}

		private void DetectColumns()
		{
			idColumn = FindColumn("id", "transaction_id");
			dateColumn = FindColumn("transaction_date", "created_at", "created_on", "date", "timestamp");
			typeColumn = FindColumn("type");
			amountColumn = FindColumn("amount");
		}

		private string FindColumn(params string[] candidates)
		{
			foreach (string candidate in candidates)
			{
				DataColumn column = rawTransactions.Columns
					.Cast<DataColumn>()
					.FirstOrDefault(item => string.Equals(item.ColumnName, candidate, StringComparison.OrdinalIgnoreCase));
				if (column != null)
					return column.ColumnName;
			}

			return null;
		}

		private void PopulateCategoryFilter()
		{
			string previousSelection = categoryFilter.SelectedItem as string;
			categoryFilter.BeginUpdate();
			categoryFilter.Items.Clear();
			categoryFilter.Items.Add("All");

			if (rawTransactions.Columns.Contains(CategoryColumn))
			{
				var categories = rawTransactions.Rows
					.Cast<DataRow>()
					.Select(row => Convert.ToString(row[CategoryColumn]))
					.Where(value => !string.IsNullOrWhiteSpace(value))
					.Distinct(StringComparer.OrdinalIgnoreCase)
					.OrderBy(value => value);

				foreach (string category in categories)
					categoryFilter.Items.Add(category);
			}

			categoryFilter.SelectedIndex = categoryFilter.Items.Contains(previousSelection)
				? categoryFilter.Items.IndexOf(previousSelection)
				: 0;
			categoryFilter.EndUpdate();
		}

		private void ApplyFilters()
		{
			transactionGrid.Rows.Clear();
			transactionGrid.Columns.Clear();

			AddGridColumns();

			string selectedType = typeFilter.SelectedItem as string ?? "All";
			string selectedCategory = categoryFilter.SelectedItem as string ?? "All";
			var rows = rawTransactions.Rows.Cast<DataRow>()
				.Where(row => MatchesType(row, selectedType))
				.Where(row => MatchesCategory(row, selectedCategory))
				.ToList();

			SortRows(rows);
			foreach (DataRow row in rows)
				AddGridRow(row);

			lblEmpty.Visible = rows.Count == 0;
		}

		private void AddGridColumns()
		{
			if (!string.IsNullOrEmpty(idColumn))
				transactionGrid.Columns.Add("TransactionId", "Transaction ID");
			if (!string.IsNullOrEmpty(dateColumn))
				transactionGrid.Columns.Add("TransactionDate", "Date / Time");

			transactionGrid.Columns.Add("TransactionType", "Type");
			transactionGrid.Columns.Add("Category", "Category");
			transactionGrid.Columns.Add("Amount", "Amount");

			foreach (DataGridViewColumn column in transactionGrid.Columns)
			{
				column.ReadOnly = true;
				column.SortMode = DataGridViewColumnSortMode.NotSortable;
				column.MinimumWidth = 90;
			}

			if (transactionGrid.Columns.Contains("TransactionId"))
				transactionGrid.Columns["TransactionId"].Width = 110;
			if (transactionGrid.Columns.Contains("TransactionDate"))
				transactionGrid.Columns["TransactionDate"].Width = 170;
			transactionGrid.Columns["TransactionType"].Width = 110;
			transactionGrid.Columns["Category"].Width = 180;
			transactionGrid.Columns["Amount"].Width = 140;
			transactionGrid.Columns["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			transactionGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			if (transactionGrid.Columns.Contains("TransactionId"))
				transactionGrid.Columns["TransactionId"].FillWeight = 12;
			if (transactionGrid.Columns.Contains("TransactionDate"))
				transactionGrid.Columns["TransactionDate"].FillWeight = 22;
			transactionGrid.Columns["TransactionType"].FillWeight = 15;
			transactionGrid.Columns["Category"].FillWeight = 25;
			transactionGrid.Columns["Amount"].FillWeight = 16;
		}

		private bool MatchesType(DataRow row, string selectedType)
		{
			if (selectedType == "All" || string.IsNullOrEmpty(typeColumn))
				return true;

			string type = Convert.ToString(row[typeColumn]);
			return selectedType == "Deposits"
				? string.Equals(type, "deposit", StringComparison.OrdinalIgnoreCase)
				: string.Equals(type, "withdrawal", StringComparison.OrdinalIgnoreCase);
		}

		private bool MatchesCategory(DataRow row, string selectedCategory)
		{
			if (selectedCategory == "All" || !rawTransactions.Columns.Contains(CategoryColumn))
				return true;

			return string.Equals(
				Convert.ToString(row[CategoryColumn]),
				selectedCategory,
				StringComparison.OrdinalIgnoreCase);
		}

		private void SortRows(List<DataRow> rows)
		{
			if (!string.IsNullOrEmpty(dateColumn))
			{
				rows.Sort((left, right) => GetDate(right).CompareTo(GetDate(left)));
			}
			else if (!string.IsNullOrEmpty(idColumn))
			{
				rows.Sort((left, right) => GetDecimal(right, idColumn).CompareTo(GetDecimal(left, idColumn)));
			}
		}

		private DateTime GetDate(DataRow row)
		{
			DateTime.TryParse(
				Convert.ToString(row[dateColumn]),
				CultureInfo.CurrentCulture,
				DateTimeStyles.None,
				out DateTime value);
			return value;
		}

		private decimal GetDecimal(DataRow row, string columnName)
		{
			decimal.TryParse(Convert.ToString(row[columnName]), out decimal value);
			return value;
		}

		private void AddGridRow(DataRow row)
		{
			var values = new List<object>();
			if (!string.IsNullOrEmpty(idColumn))
				values.Add(Convert.ToString(row[idColumn]));
			if (!string.IsNullOrEmpty(dateColumn))
				values.Add(FormatDate(row[dateColumn]));

			string type = Convert.ToString(row[typeColumn]);
			values.Add(string.Equals(type, "withdrawal", StringComparison.OrdinalIgnoreCase)
				? "Withdrawal"
				: "Deposit");
			values.Add(rawTransactions.Columns.Contains(CategoryColumn)
				? Convert.ToString(row[CategoryColumn])
				: "Uncategorized");
			values.Add(FormatAmount(row[amountColumn]));
			transactionGrid.Rows.Add(values.ToArray());
		}

		private string FormatDate(object value)
		{
			if (DateTime.TryParse(Convert.ToString(value), out DateTime date))
				return date.ToString("yyyy-MM-dd HH:mm:ss");
			return Convert.ToString(value);
		}

		private string FormatAmount(object value)
		{
			if (decimal.TryParse(Convert.ToString(value), out decimal amount))
				return $"₱{amount:N2}";
			return Convert.ToString(value);
		}

		private void typeFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
			ApplyFilters();
		}

		private void categoryFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
			ApplyFilters();
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			LoadTransactions();
		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			Close();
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

					switch (key)
					{
						case 'A':
							if (typeFilter.Items.Count > 0)
								typeFilter.SelectedIndex = (typeFilter.SelectedIndex + 1) % typeFilter.Items.Count;
							break;
						case 'B':
							if (categoryFilter.Items.Count > 0)
								categoryFilter.SelectedIndex = (categoryFilter.SelectedIndex + 1) % categoryFilter.Items.Count;
							break;
						case 'C':
							btnRefresh.PerformClick();
							break;
						case 'D':
							typeFilter.SelectedIndex = 0;
							categoryFilter.SelectedIndex = 0;
							break;
						case '*':
							btnBack.PerformClick();
							break;
					}
				}));
			}
			catch (InvalidOperationException) { }
		}

		private void TransactionHistoryForm_Resize(object sender, EventArgs e)
		{
			ApplyResponsiveLayout();
		}

		private void ApplyResponsiveLayout()
		{
			if (transactionGrid == null || pnlFooter == null || securityFooter == null)
				return;

			const int filterGroupWidth = 610;
			int filterLeft = Math.Max(24, (ClientSize.Width - filterGroupWidth) / 2);
			lblTitle.Location = new Point(24, pnlHeader.Height + 12);
			lblTitle.Width = Math.Max(0, ClientSize.Width - 48);
			int filterTop = lblTitle.Bottom + 6;
			lblType.Left = filterLeft;
			lblType.Top = filterTop + 3;
			typeFilter.Left = filterLeft + 45;
			typeFilter.Top = filterTop;
			lblCategory.Left = filterLeft + 215;
			lblCategory.Top = filterTop + 3;
			categoryFilter.Left = filterLeft + 290;
			categoryFilter.Top = filterTop;
			btnRefresh.Location = new Point(filterLeft + 480, filterTop - 3);

			int contentWidth = Math.Min(1400, Math.Max(0, ClientSize.Width - 48));
			int contentLeft = Math.Max(24, (ClientSize.Width - contentWidth) / 2);
			int gridTop = filterTop + 50;
			transactionGrid.Location = new Point(contentLeft, gridTop);
			transactionGrid.Width = contentWidth;
			transactionGrid.Height = Math.Max(0, ClientSize.Height - pnlFooter.Height - gridTop - 24);
			lblEmpty.Left = Math.Max(contentLeft + 12, contentLeft + (contentWidth - lblEmpty.Width) / 2);
			lblEmpty.Top = transactionGrid.Top + Math.Max(0, (transactionGrid.Height - lblEmpty.Height) / 2);
			dateTimeLabel.Location = new Point(
				Math.Max(24, securityFooter.ClientSize.Width - dateTimeLabel.Width - 24),
				Math.Max(8, (securityFooter.ClientSize.Height - dateTimeLabel.Height) / 2));
		}
	}
}
