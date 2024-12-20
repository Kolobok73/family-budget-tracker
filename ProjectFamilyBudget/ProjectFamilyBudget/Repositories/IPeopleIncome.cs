using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectFamilyBudget.Entities;

namespace ProjectFamilyBudget.Repositories;

public interface IPeopleIncome
{
    IEnumerable<PeopleIncome> ReadPeopleIncome(DateTime? dateForm = null, DateTime? dateTo = null, int? peopleId = null, int? incomeId = null);
    void CreatePeopleIncome(PeopleIncome peopleIncome);
    void DeletPeopleIncome(int id);
}
