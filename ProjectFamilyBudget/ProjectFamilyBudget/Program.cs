using Unity;
using Unity.Lifetime; // Для управления временем жизни объектов
using ProjectFamilyBudget.Repositories; // Пространство имен для репозиториев
using ProjectFamilyBudget.Repositories.Implementations;
using ProjectFamilyBudget; // Пространство имен для реализаций репозиториев

internal static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(CreateContainer().Resolve<FormFamilyBudget>());

    }

    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();

        container.RegisterType<IPeople, PeopleRepository>(new TransientLifetimeManager());
        container.RegisterType<IIncome, IncomeRepository>(new TransientLifetimeManager());
        container.RegisterType<IExpense, ExpenseRepository>(new TransientLifetimeManager());
        container.RegisterType<IPeopleIncome, PeopleIncomeRepository>(new TransientLifetimeManager());
        container.RegisterType<IPeopleExpense, PeopleExpenseRepository>(new TransientLifetimeManager());

        return container;
    }
}
