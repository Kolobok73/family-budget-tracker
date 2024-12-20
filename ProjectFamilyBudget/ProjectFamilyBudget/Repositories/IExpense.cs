using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectFamilyBudget.Entities;

namespace ProjectFamilyBudget.Repositories;

public interface IExpense
{
    IEnumerable<Expense> ReadExpense();
    Expense ReadExpenseById(int id);
    void CreateExpense(Expense expense);
    void UpdateExpense(Expense expense);
    void DeleteExpense(int id);
}

