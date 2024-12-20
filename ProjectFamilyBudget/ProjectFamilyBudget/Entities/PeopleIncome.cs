using ProjectFamilyBudget.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFamilyBudget.Entities;

public class PeopleIncome
{
    public int Id { get; private set; }
    public int PeopleId { get; private set; }
    public DateTime DataReciept { get; private set; }
    public IEnumerable<IncomePeopleIncome> IncomePeopleIncomes { get; private set; } = [];
    public static PeopleIncome CreateOperation(int id, int peopleId,DateTime dataReciept,IEnumerable<IncomePeopleIncome> incomePeopleIncomes)
    {
        return new PeopleIncome
        {
            Id = id,
            PeopleId = peopleId,
            DataReciept = dataReciept,
            IncomePeopleIncomes = incomePeopleIncomes
        };
    }
    public static PeopleIncome CreateOperation(TempIncomePeopleIncome tempIncomePeopleIncome, IEnumerable<IncomePeopleIncome> incomePeopleIncomes)
    {
        return new PeopleIncome
        {
            Id = tempIncomePeopleIncome.Id,
            PeopleId = tempIncomePeopleIncome.PeopleId,
            DataReciept = tempIncomePeopleIncome.DataReciept,
            IncomePeopleIncomes = incomePeopleIncomes
        };
    }
}
