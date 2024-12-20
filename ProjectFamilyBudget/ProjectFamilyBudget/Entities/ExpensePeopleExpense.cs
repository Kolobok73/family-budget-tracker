using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFamilyBudget.Entities;

public class ExpensePeopleExpense
{
    public int PeopleExpenseId { get; private set; }
    public int ExpenseId { get; private set; }
    public int Sum { get; private set; }
    public string ExpenseName { get; private set; } = string.Empty;
    public static ExpensePeopleExpense CreateElement(int peopleExpenseId, int expenseId, int sum)
    {
        return new ExpensePeopleExpense
        {
            PeopleExpenseId = peopleExpenseId,
            ExpenseId = expenseId,
            Sum = sum
        };
    }
}
