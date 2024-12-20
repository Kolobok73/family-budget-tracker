using Microsoft.VisualBasic.FileIO;
using ProjectFamilyBudget.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFamilyBudget.Entities;

public class People
{
    public int Id { get; private set; }
    [DisplayName("Имя")]
    public string Name { get; private set; } = string.Empty;
    [DisplayName("Фамилия")]
    public string LastName { get; private set; } = string.Empty;
    public string FullName => $"{Name} {LastName}";
    [DisplayName("Возраст")]
    public int Age {  get; private set; }
    [DisplayName("Член семьи")]
    public FamilyMemberType MemberType { get; private set; }
    public static People CreateEntity(int id, string name,string lastName, int age, FamilyMemberType memberType)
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
