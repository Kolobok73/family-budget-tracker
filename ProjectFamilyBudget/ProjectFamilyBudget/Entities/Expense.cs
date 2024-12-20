using ProjectFamilyBudget.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFamilyBudget.Entities;

public class Expense
{
    public int Id { get; private set; }
    [DisplayName("Тип расхода")]
    public IncomeExpenseType ExpenseType { get; private set; }
    [DisplayName("Название")]
    public string Name { get; private set; } = string.Empty;
    [DisplayName("Категория")]
    public string ExpenseCategory { get; private set; } = string.Empty;
    public static Expense CreateEntity(int id,IncomeExpenseType expenseType, string name, string expenseCategory)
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
