using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectFamilyBudget.Entities.Enums;

namespace ProjectFamilyBudget.Entities;

public class Expense
{
    public int Id { get; private set; }
    public IncomeExpenseType ExpenseType { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string ExpenseCategory { get; private set; } = string.Empty;

    public static Expense CreateEntity(int id, IncomeExpenseType expenseType, string name, string expenseCategory)
    {
        return new Expense
        {
            Id = id,
            ExpenseType = expenseType,
            Name = name,
            ExpenseCategory = expenseCategory
        };
    }
}
