using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectFamilyBudget.Entities;

namespace ProjectFamilyBudget.Repositories.Implementations;

public class PeopleExpenseRepository : IPeopleExpense
{
    public IEnumerable<PeopleExpense> ReadPeopleExpense(DateTime? dateForm = null, DateTime? dateTo = null, int? peopleId = null, int? expenseId = null)
    {
        return [];
    }

    public void CreatePeopleExpense(PeopleExpense peopleExpense)
    {

    }

    public void DeletPeopleExpense(int id)
    {

    }
}
