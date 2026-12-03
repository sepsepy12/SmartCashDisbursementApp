using System;
using System.Collections.Generic;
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
    }

    public sealed class CounselingAnalysis
    {
        public string BudgetAdvice { get; set; } = string.Empty;
        public string SavingsAdvice { get; set; } = string.Empty;
        public string SpendingAdvice { get; set; } = string.Empty;
    }

    public class DecisionSupportSystem
    {
        public Dictionary<string, decimal> AutoAllocate(decimal totalAmount)
        {
            decimal needs = Math.Round(totalAmount * 0.50m, 2);
            decimal wants = Math.Round(totalAmount * 0.30m, 2);
            decimal savings = totalAmount - needs - wants;

            return new Dictionary<string, decimal>
            {
                { "Needs", needs },
                { "Wants", wants },
                { "Savings", savings }
            };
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

            return new CounselingAnalysis
            {
                BudgetAdvice = AnalyzeBudget(categories),
                SavingsAdvice = AnalyzeGoals(goals),
                SpendingAdvice = AnalyzeSpending(transactions, periodStart, periodEnd)
            };
        }

        private static string AnalyzeBudget(IReadOnlyCollection<BudgetCategory> categories)
        {
            var names = new[] { "Needs", "Wants", "Savings" };
            var shares = new[] { 0.50m, 0.30m, 0.20m };
            var knownCategories = names
                .Select(name => categories.FirstOrDefault(category => string.Equals(category.Name, name, StringComparison.OrdinalIgnoreCase)))
                .ToArray();
            var balances = names
                .Select((name, index) => knownCategories[index] == null
                    ? $"{name}: unavailable (no category record)"
                    : $"{name} ₱{knownCategories[index].Allocated:N2}")
                .ToList();
            var advice = new List<string>
            {
                "Available balances from budget_categories.allocated_amount: " + string.Join(", ", balances) + "."
            };

            var missing = names
                .Where((name, index) => knownCategories[index] == null)
                .ToList();
            if (missing.Count > 0)
            {
                advice.Add("No 50/30/20 distribution comparison was generated because category data is incomplete.");
                for (int i = 0; i < names.Length; i++)
                {
                    if (knownCategories[i] != null && knownCategories[i].Allocated <= 0)
                        advice.Add($"{names[i]} has no positive available balance (₱{knownCategories[i].Allocated:N2}). Review planned expenses and consider adding funds to this category if it fits your priorities.");
                }
                return string.Join(Environment.NewLine, advice);
            }

            decimal totalBalance = knownCategories.Sum(category => category.Allocated);

            if (totalBalance <= 0)
            {
                advice.Add("There are no positive available funds across these categories. Check current balances before planning expenses. The 50/30/20 rule is a guide, not a required balance split.");
                return string.Join(Environment.NewLine, advice);
            }

            advice.Add($"Combined category balance: ₱{totalBalance:N2}. The 50/30/20 comparison below is a budgeting reference; specific-category deposits and withdrawals can change the balance mix.");
            advice.Add($"Current balance distribution: Needs {knownCategories[0].Allocated / totalBalance:P0}, Wants {knownCategories[1].Allocated / totalBalance:P0}, Savings {knownCategories[2].Allocated / totalBalance:P0}.");
            for (int i = 0; i < names.Length; i++)
            {
                decimal balance = knownCategories[i].Allocated;
                if (balance <= 0)
                {
                    advice.Add($"{names[i]} has no positive available balance (₱{balance:N2}). Review planned expenses and consider adding funds to this category if it fits your priorities.");
                    continue;
                }

                decimal actualShare = balance / totalBalance;
                if (actualShare < shares[i])
                {
                    advice.Add($"{names[i]} is {actualShare:P0} of the current category balance, below the 50/30/20 guide's {shares[i]:P0} reference. Review upcoming expenses and category deposits; this comparison does not mean balances must match the guide.");
                }
            }

            return string.Join(Environment.NewLine, advice);
        }

        private static string AnalyzeGoals(IReadOnlyCollection<SavedGoal> goals)
        {
            if (goals.Count == 0)
                return "No savings goals are currently recorded. Consider creating a realistic target in Goal Planning and reviewing it as your circumstances change.";

            var advice = new List<string>();
            foreach (SavedGoal goal in goals)
            {
                if (goal.TargetAmount <= 0)
                    continue;

                decimal currentProgress = Math.Max(0, goal.CurrentBalance);
                decimal remaining = Math.Max(0, goal.TargetAmount - currentProgress);
                decimal percentage = Math.Min(100, currentProgress / goal.TargetAmount * 100);

                if (remaining == 0)
                {
                    advice.Add($"{goal.CategoryName} goal status: completed at ₱{currentProgress:N2} of ₱{goal.TargetAmount:N2}. Congratulations; consider setting another realistic goal.");
                    continue;
                }

                bool overdue = goal.TargetDate.Date < DateTime.Today;
                string status = overdue ? "overdue" : "in progress";
                string timing = overdue ? " The target date has passed; consider reviewing the goal timeline." : string.Empty;
                advice.Add($"{goal.CategoryName} goal status: {status}; {percentage:F1}% progress (₱{currentProgress:N2} of ₱{goal.TargetAmount:N2}); ₱{remaining:N2} remains. Continue regular deposits to this category.{timing} Progress uses the current category balance; goal funds are not reserved or deducted separately.");
            }

            return advice.Count == 0
                ? "No valid savings goal targets are available for analysis."
                : string.Join(Environment.NewLine, advice);
        }

        private static string AnalyzeSpending(IReadOnlyCollection<RecentTransaction> transactions, DateTime periodStart, DateTime periodEnd)
        {
            var deposits = transactions.Where(transaction => string.Equals(transaction.Type, "deposit", StringComparison.OrdinalIgnoreCase)).ToList();
            var withdrawals = transactions.Where(transaction => string.Equals(transaction.Type, "withdrawal", StringComparison.OrdinalIgnoreCase)).ToList();
            string period = $"{periodStart:MMM d}–{periodEnd.AddDays(-1):MMM d}";

            if (transactions.Count == 0)
                return $"No deposits or withdrawals were recorded from {periodStart:MMM d} through {periodEnd.AddDays(-1):MMM d}. There is not enough recent transaction history to assess spending patterns.";

            var advice = new List<string>
            {
                $"From {period}: deposits total ₱{deposits.Sum(transaction => transaction.Amount):N2} ({deposits.Count}), and withdrawals total ₱{withdrawals.Sum(transaction => transaction.Amount):N2} ({withdrawals.Count})."
            };

            var withdrawalCategories = withdrawals
                .GroupBy(transaction => transaction.CategoryName)
                .Select(group => new { Category = group.Key, Amount = group.Sum(transaction => transaction.Amount) })
                .OrderByDescending(group => group.Amount)
                .ToList();
            if (withdrawalCategories.Count > 0)
                advice.Add("Withdrawal totals by category: " + string.Join("; ", withdrawalCategories.Select(category => $"{category.Category} ₱{category.Amount:N2}")) + ".");

            if (withdrawals.Count < 3)
            {
                advice.Add("Recent withdrawal history is limited (fewer than three records), so no spending-pattern or high-withdrawal category conclusion was generated.");
                return string.Join(Environment.NewLine, advice);
            }

            decimal withdrawalTotal = withdrawals.Sum(transaction => transaction.Amount);
            var highWithdrawalCategories = withdrawalCategories
                .Where(group => withdrawalTotal > 0 && group.Amount / withdrawalTotal >= 0.40m)
                .ToList();

            if (highWithdrawalCategories.Count == 0)
            {
                advice.Add("No category accounts for 40% or more of recent withdrawals; no concentrated high-withdrawal category was identified.");
            }
            else
            {
                foreach (var category in highWithdrawalCategories)
                    advice.Add($"{category.Category} accounts for {category.Amount / withdrawalTotal:P0} of recent withdrawals (₱{category.Amount:N2}). Review these transactions against your plans before making additional purchases.");
            }

            return string.Join(Environment.NewLine, advice);
        }
    }
}
