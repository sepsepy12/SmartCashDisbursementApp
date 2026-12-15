using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SmartCashDisbursementApp
{
    public class BudgetCategory
    {
        public string Name { get; set; }
        public decimal Allocated { get; set; }
        public decimal Spent { get; set; }
        public decimal Remaining => Allocated - Spent;
    }

    public class SavedGoal
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public decimal TargetAmount { get; set; }
        public DateTime TargetDate { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal ProgressPercentage => TargetAmount <= 0 || CurrentBalance <= 0
            ? 0
            : Math.Min(100, CurrentBalance / TargetAmount * 100);
        public decimal RemainingAmount => Math.Max(0, TargetAmount - Math.Max(0, CurrentBalance));
        public bool IsComplete => TargetAmount > 0 && CurrentBalance >= TargetAmount;
        public bool IsOverdue(DateTime today) => !IsComplete && TargetDate.Date < today.Date;
    }

    public enum CounselingRecommendationPriority
    {
        Critical,
        High,
        Medium,
        Informational
    }

    public enum CounselingRecommendationType
    {
        BudgetStatus,
        SavingsGoal,
        SpendingPattern
    }

    public sealed class CounselingRecommendation
    {
        public string Title { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
        public CounselingRecommendationPriority Priority { get; init; }
        public CounselingRecommendationType Type { get; init; }
    }

    public sealed class CounselingAnalysis
    {
        public IReadOnlyList<CounselingRecommendation> Recommendations { get; init; } = Array.Empty<CounselingRecommendation>();
    }

    public class DecisionSupportSystem
    {
        public Dictionary<string, decimal> AutoAllocate(
            decimal depositAmount,
            IReadOnlyDictionary<string, decimal> currentBalances)
        {
            if (depositAmount <= 0 || depositAmount % 50m != 0)
                throw new ArgumentOutOfRangeException(nameof(depositAmount), "Automated deposits must be positive multiples of ₱50.");

            currentBalances ??= new Dictionary<string, decimal>();

            string[] priorityOrder = { "Needs", "Wants", "Savings" };
            var balances = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var allocations = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (string category in priorityOrder)
            {
                decimal balance = currentBalances.TryGetValue(category, out decimal value) ? value : 0m;
                if (balance < 0)
                    throw new ArgumentOutOfRangeException(nameof(currentBalances), "Category balances cannot be negative.");

                balances[category] = balance;
                allocations[category] = 0m;
            }

            decimal runningTotal = balances.Values.Sum();
            int increments = checked((int)(depositAmount / 50m));

            for (int i = 0; i < increments; i++)
            {
                decimal nextTotal = runningTotal + 50m;
                decimal largestShortfall = decimal.MinValue;
                string selectedCategory = priorityOrder[0];

                foreach (string category in priorityOrder)
                {
                    decimal targetPercentage = category == "Needs" ? 0.50m
                        : category == "Wants" ? 0.30m
                        : 0.20m;
                    decimal targetBalance = nextTotal * targetPercentage;
                    decimal shortfall = targetBalance - balances[category];

                    // Strict greater-than preserves the stated tie-break order:
                    // Needs first, then Wants, then Savings.
                    if (shortfall > largestShortfall)
                    {
                        largestShortfall = shortfall;
                        selectedCategory = category;
                    }
                }

                balances[selectedCategory] += 50m;
                allocations[selectedCategory] += 50m;
                runningTotal = nextTotal;
            }

            return allocations;
        }

        public bool CanWithdraw(BudgetCategory category, decimal requestedAmount)
        {
            if (requestedAmount <= 0) return false;
            return requestedAmount <= category.Remaining;
        }

        public string GetInsufficientBalanceRecommendation(string categoryName, decimal availableBalance, decimal requestedAmount)
        {
            string recommendation = categoryName switch
            {
                "Needs" => "Consider reducing the withdrawal amount or depositing additional funds into your Needs category.",
                "Wants" => "Consider postponing non-essential purchases, reducing the requested amount, or depositing additional funds into your Wants category.",
                "Savings" => "Consider whether the expense is necessary before using your savings. If possible, reduce the withdrawal amount to preserve your savings goal.",
                _ => "Consider reducing the withdrawal amount or adding funds to the selected category before trying again."
            };

            return $"Your {categoryName} budget does not have enough available funds for this withdrawal.\n" +
                $"Available balance: ₱{availableBalance:F2}\nRequested amount: ₱{requestedAmount:F2}\n\n" +
                recommendation;
        }

        public CounselingAnalysis AnalyzeCounselingData(
            IReadOnlyCollection<BudgetCategory> categories,
            IReadOnlyCollection<SavedGoal> goals,
            IReadOnlyCollection<RecentTransaction> transactions,
            DateTime periodStart,
            DateTime periodEnd)
        {
            categories ??= Array.Empty<BudgetCategory>();
            goals ??= Array.Empty<SavedGoal>();
            transactions ??= Array.Empty<RecentTransaction>();

            var validCategories = categories.Where(category => category != null).ToList();
            var validGoals = goals.Where(goal => goal != null).ToList();
            var periodTransactions = transactions
                .Where(transaction => transaction != null
                    && transaction.CreatedAt >= periodStart
                    && transaction.CreatedAt < periodEnd
                    && transaction.Amount > 0)
                .ToList();
            var recommendations = new List<CounselingRecommendation>();

            AnalyzeBudget(validCategories, validGoals, periodTransactions, recommendations);
            AnalyzeGoals(validGoals, recommendations);
            AnalyzeSpending(periodTransactions, periodStart, periodEnd, recommendations);

            return new CounselingAnalysis
            {
                Recommendations = recommendations
                    .OrderBy(recommendation => recommendation.Priority)
                    .ThenBy(recommendation => recommendation.Type)
                    .ThenBy(recommendation => recommendation.Category, StringComparer.OrdinalIgnoreCase)
                    .ToArray()
            };
        }

        private static void AnalyzeBudget(
            IReadOnlyCollection<BudgetCategory> categories,
            IReadOnlyCollection<SavedGoal> goals,
            IReadOnlyCollection<RecentTransaction> transactions,
            ICollection<CounselingRecommendation> recommendations)
        {
            string[] categoryNames = { "Needs", "Wants", "Savings" };
            foreach (string name in categoryNames)
            {
                BudgetCategory? category = categories.FirstOrDefault(candidate =>
                    string.Equals(candidate.Name, name, StringComparison.OrdinalIgnoreCase));
                if (category == null)
                {
                    AddRecommendation(recommendations, "Balance unavailable", $"No current {name} category balance is available to assess. Review the category record before relying on a balance recommendation.", name, CounselingRecommendationPriority.Informational, CounselingRecommendationType.BudgetStatus);
                    continue;
                }

                decimal balance = category.Allocated;
                decimal recentWithdrawals = transactions
                    .Where(transaction => string.Equals(transaction.CategoryName, name, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(transaction.Type, "withdrawal", StringComparison.OrdinalIgnoreCase))
                    .Sum(transaction => transaction.Amount);

                if (balance <= 0)
                {
                    CounselingRecommendationPriority priority = name switch
                    {
                        "Needs" => CounselingRecommendationPriority.Critical,
                        "Wants" => CounselingRecommendationPriority.High,
                        _ => CounselingRecommendationPriority.Informational
                    };
                    string message = name switch
                    {
                        "Needs" => $"Needs has {FormatPeso(balance)} available. Deposit funds into Needs before attempting essential withdrawals.",
                        "Wants" => $"Wants has {FormatPeso(balance)} available. Postpone non-essential purchases until funds are available.",
                        _ => $"Savings has {FormatPeso(balance)} available. Consider starting or continuing regular deposits when your budget allows."
                    };
                    AddRecommendation(recommendations, $"{name} balance needs attention", message, name, priority, CounselingRecommendationType.BudgetStatus);
                    continue;
                }

                if (recentWithdrawals > 0 && balance <= recentWithdrawals && name == "Needs")
                {
                    AddRecommendation(recommendations, "Prioritize essential expenses", $"Needs has {FormatPeso(balance)} available, at or below the {FormatPeso(recentWithdrawals)} withdrawn from Needs in the last 14 days. Review upcoming essential expenses and prioritize them.", name, CounselingRecommendationPriority.High, CounselingRecommendationType.BudgetStatus);
                }
                else if (recentWithdrawals > 0 && balance <= recentWithdrawals && name == "Wants")
                {
                    AddRecommendation(recommendations, "Reduce discretionary spending", $"Wants has {FormatPeso(balance)} available, at or below the {FormatPeso(recentWithdrawals)} withdrawn from Wants in the last 14 days. Consider reducing or postponing non-essential purchases.", name, CounselingRecommendationPriority.Medium, CounselingRecommendationType.BudgetStatus);
                }
                else if (name == "Savings")
                {
                    SavedGoal? savingsGoal = goals.FirstOrDefault(goal =>
                        goal.TargetAmount > 0
                        && string.Equals(goal.CategoryName, name, StringComparison.OrdinalIgnoreCase)
                        && goal.CurrentBalance < goal.TargetAmount);
                    string message = savingsGoal == null
                        ? $"Savings has {FormatPeso(balance)} available. Continue a regular savings habit that fits your budget."
                        : $"Savings has {FormatPeso(balance)} available against the active goal target of {FormatPeso(savingsGoal.TargetAmount)}. Consider contributing gradually as your budget allows; goal funds are not reserved from this balance.";
                    AddRecommendation(recommendations, "Maintain savings discipline", message, name, CounselingRecommendationPriority.Informational, CounselingRecommendationType.BudgetStatus);
                }
                else
                {
                    string guidance = name == "Needs"
                        ? "Prioritize planned essential expenses and review the balance before withdrawing."
                        : "Spend within the available balance and keep non-essential purchases aligned with your plans.";
                    AddRecommendation(recommendations, $"{name} balance available", $"{name} has {FormatPeso(balance)} available. {guidance}", name, CounselingRecommendationPriority.Informational, CounselingRecommendationType.BudgetStatus);
                }
            }
        }

        private static void AnalyzeGoals(IReadOnlyCollection<SavedGoal> goals, ICollection<CounselingRecommendation> recommendations)
        {
            SavedGoal[] validGoals = goals.Where(goal => goal.TargetAmount > 0).ToArray();
            if (validGoals.Length == 0)
            {
                string message = goals.Count == 0
                    ? "No active savings goals are available. Consider creating a realistic goal in Goal Planning."
                    : "No valid savings goal targets are available to assess. Review the saved target amounts.";
                AddRecommendation(recommendations, "Review savings goals", message, "Savings", CounselingRecommendationPriority.Informational, CounselingRecommendationType.SavingsGoal);
                return;
            }

            foreach (SavedGoal goal in goals)
            {
                if (goal.TargetAmount <= 0)
                    continue;

                decimal currentProgress = Math.Max(0, goal.CurrentBalance);
                decimal remaining = goal.RemainingAmount;
                decimal percentage = goal.ProgressPercentage;

                if (goal.IsComplete)
                {
                    AddRecommendation(recommendations, $"{goal.CategoryName} goal completed", $"Congratulations. The current {goal.CategoryName} balance is {FormatPeso(currentProgress)} against the {FormatPeso(goal.TargetAmount)} target. Consider setting another realistic goal. Goal funds are not reserved separately.", goal.CategoryName, CounselingRecommendationPriority.Informational, CounselingRecommendationType.SavingsGoal);
                    continue;
                }

                bool overdue = goal.IsOverdue(DateTime.Today);
                CounselingRecommendationPriority priority = overdue
                    ? CounselingRecommendationPriority.High
                    : CounselingRecommendationPriority.Informational;
                string message = overdue
                    ? $"This goal is overdue and incomplete: {percentage:F1}% progress ({FormatPeso(currentProgress)} of {FormatPeso(goal.TargetAmount)}); {FormatPeso(remaining)} remains. Review the target date or contribution plan. Progress uses the current category balance; goal funds are not reserved separately."
                    : currentProgress <= 0
                        ? $"This goal is at 0% progress ({FormatPeso(currentProgress)} of {FormatPeso(goal.TargetAmount)}); {FormatPeso(remaining)} remains. Consider realistic incremental contributions that fit your budget; no fixed contribution amount is assumed. The goal does not reserve funds separately."
                        : $"This goal is in progress at {percentage:F1}% ({FormatPeso(currentProgress)} of {FormatPeso(goal.TargetAmount)}); {FormatPeso(remaining)} remains. Continue contributing consistently at a pace that fits your budget. Progress uses the current category balance; goal funds are not reserved separately.";
                AddRecommendation(recommendations, overdue ? $"{goal.CategoryName} goal is overdue" : $"{goal.CategoryName} goal in progress", message, goal.CategoryName, priority, CounselingRecommendationType.SavingsGoal);
            }
        }

        private static void AnalyzeSpending(
            IReadOnlyCollection<RecentTransaction> transactions,
            DateTime periodStart,
            DateTime periodEnd,
            ICollection<CounselingRecommendation> recommendations)
        {
            RecentTransaction[] periodTransactions = transactions
                .Where(transaction => transaction.CreatedAt >= periodStart && transaction.CreatedAt < periodEnd)
                .ToArray();
            if (periodTransactions.Length == 0)
            {
                AddRecommendation(recommendations, "Recent transaction history unavailable", $"No deposits or withdrawals were recorded from {periodStart:MMM d} through {periodEnd.AddDays(-1):MMM d}. There is not enough recent transaction history to assess spending patterns.", "Transactions", CounselingRecommendationPriority.Informational, CounselingRecommendationType.SpendingPattern);
                return;
            }

            RecentTransaction[] deposits = periodTransactions
                .Where(transaction => string.Equals(transaction.Type, "deposit", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            RecentTransaction[] withdrawals = periodTransactions
                .Where(transaction => string.Equals(transaction.Type, "withdrawal", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            AddRecommendation(
                recommendations,
                "14-day transaction summary",
                $"From {periodStart:MMM d} through {periodEnd.AddDays(-1):MMM d}: deposits totaled {FormatPeso(deposits.Sum(transaction => transaction.Amount))} across {deposits.Length} transactions; withdrawals totaled {FormatPeso(withdrawals.Sum(transaction => transaction.Amount))} across {withdrawals.Length} transactions.",
                "Transactions",
                CounselingRecommendationPriority.Informational,
                CounselingRecommendationType.SpendingPattern);

            if (withdrawals.Length == 0)
            {
                AddRecommendation(recommendations, "No recent withdrawals", "No withdrawals were recorded in this period, so there is no withdrawal pattern to compare.", "Transactions", CounselingRecommendationPriority.Informational, CounselingRecommendationType.SpendingPattern);
                return;
            }

            var categoryTotals = withdrawals
                .GroupBy(transaction => string.IsNullOrWhiteSpace(transaction.CategoryName) ? "Uncategorized" : transaction.CategoryName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(group => new
                {
                    Category = group.Key,
                    Amount = group.Sum(transaction => transaction.Amount),
                    Count = group.Count()
                })
                .OrderByDescending(group => group.Amount)
                .ToArray();
            string categorySummary = string.Join("; ", categoryTotals.Select(group => $"{group.Category}: {FormatPeso(group.Amount)} ({group.Count})"));
            string leadingCategoryNote = categoryTotals.Length > 1
                ? $" {categoryTotals[0].Category} had the highest recorded withdrawal total; this comparison alone does not establish overspending."
                : string.Empty;
            AddRecommendation(recommendations, "Withdrawals by category", $"Category totals and transaction counts: {categorySummary}.{leadingCategoryNote}", "Transactions", CounselingRecommendationPriority.Informational, CounselingRecommendationType.SpendingPattern);

            var repeated = categoryTotals.Where(group => group.Count >= 2).ToArray();
            if (repeated.Length > 0)
            {
                string repeatedSummary = string.Join("; ", repeated.Select(group => $"{group.Category}: {group.Count} withdrawals totaling {FormatPeso(group.Amount)}"));
                AddRecommendation(recommendations, "Repeated withdrawals observed", $"Repeated withdrawals occurred in the same category during this 14-day period: {repeatedSummary}. This is an observation of recorded activity, not a judgment that the spending is excessive.", "Transactions", CounselingRecommendationPriority.Informational, CounselingRecommendationType.SpendingPattern);
            }

            if (periodEnd - periodStart >= TimeSpan.FromDays(14))
            {
                DateTime split = periodStart.AddDays(7);
                RecentTransaction[] earlierWithdrawals = withdrawals.Where(transaction => transaction.CreatedAt < split).ToArray();
                RecentTransaction[] laterWithdrawals = withdrawals.Where(transaction => transaction.CreatedAt >= split).ToArray();
                if (earlierWithdrawals.Length > 0 && laterWithdrawals.Length > 0)
                {
                    decimal earlierTotal = earlierWithdrawals.Sum(transaction => transaction.Amount);
                    decimal laterTotal = laterWithdrawals.Sum(transaction => transaction.Amount);
                    string change = laterTotal > earlierTotal ? "increased" : laterTotal < earlierTotal ? "decreased" : "was unchanged";
                    AddRecommendation(recommendations, "Recent withdrawal activity comparison", $"Withdrawals {change} between the first and second seven-day periods: {FormatPeso(earlierTotal)} ({earlierWithdrawals.Length}) and {FormatPeso(laterTotal)} ({laterWithdrawals.Length}), respectively. This compares recorded amounts only.", "Transactions", CounselingRecommendationPriority.Informational, CounselingRecommendationType.SpendingPattern);
                }
            }
        }

        private static void AddRecommendation(
            ICollection<CounselingRecommendation> recommendations,
            string title,
            string message,
            string category,
            CounselingRecommendationPriority priority,
            CounselingRecommendationType type)
        {
            recommendations.Add(new CounselingRecommendation
            {
                Title = title,
                Message = message,
                Category = category,
                Priority = priority,
                Type = type
            });
        }

        private static string FormatPeso(decimal amount)
        {
            return $"₱{amount.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
        }
    }
}
