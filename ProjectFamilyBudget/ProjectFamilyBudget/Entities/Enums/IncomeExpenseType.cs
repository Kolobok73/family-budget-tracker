using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFamilyBudget.Entities.Enums;

[Flags]
public enum IncomeExpenseType
{
    None = 0,
    Constant = 1,
    Variable = 2
}

