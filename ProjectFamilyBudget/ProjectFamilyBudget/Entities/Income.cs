using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectFamilyBudget.Entities.Enums;

namespace ProjectFamilyBudget.Entities;

public class Income
{
    public int Id { get; private set; }
    public IncomeExpenseType IncomeType { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string IncomeCategory { get; private set; } = string.Empty;

    public static Income CreateEntity(int id, IncomeExpenseType incomeType, string name, string incomeCategory)
    {
        return new Income
        {
            Id = id,
            IncomeType = incomeType,
            Name = name,
            IncomeCategory = incomeCategory
        };
    }
}

