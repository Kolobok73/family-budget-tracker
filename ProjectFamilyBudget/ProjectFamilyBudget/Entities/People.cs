using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectFamilyBudget.Entities.Enums;

namespace ProjectFamilyBudget.Entities;

public class People
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public int Age { get; private set; }
    public FamilyMemberType MemberType { get; private set; }
    public static People CreateEntity(int id, string name, string lastName, int age, FamilyMemberType memberType)
    {
        return new People
        {
            Id = id,
            Name = name,
            LastName = lastName,
            Age = age,
            MemberType = memberType
        };
    }
}
