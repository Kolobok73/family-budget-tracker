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
    public DateTime DataReceipt { get; private set; }
    public IEnumerable<IncomePeopleIncome> IncomePeopleIncomes { get; private set; } = [];
    public static PeopleIncome CreateOperation(int id, int peopleId, IEnumerable<IncomePeopleIncome> incomePeopleIncomes)
    {
        return new PeopleIncome
        {
            Id = id,
            PeopleId = peopleId,
            DataReceipt = DateTime.Now,
            IncomePeopleIncomes = incomePeopleIncomes
        };
    }
}

