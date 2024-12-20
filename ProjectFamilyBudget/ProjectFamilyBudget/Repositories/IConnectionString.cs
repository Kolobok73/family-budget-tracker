using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFamilyBudget.Repositories;

public interface IConnectionString
{
    public string ConnectionString { get; }
}