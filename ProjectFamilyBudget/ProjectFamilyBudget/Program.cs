using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjectFamilyBudget.Repositories;
using ProjectFamilyBudget.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Microsoft.Logging;

namespace ProjectFamilyBudget
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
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
            container.AddExtension(new LoggingExtension(CreateLoggerFactory()));

            container.RegisterType<IPeople, PeopleRepository>();
            container.RegisterType<IIncome, IncomeRepository>();
            container.RegisterType<IExpense, ExpenseRepository>();
            container.RegisterType<IPeopleIncome, PeopleIncomeRepository>();
            container.RegisterType<IPeopleExpense, PeopleExpenseRepository>();

            container.RegisterType<IConnectionString, ConnectionString>();


            return container;
        }
        private static LoggerFactory CreateLoggerFactory()
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddSerilog(new LoggerConfiguration()
                .ReadFrom.Configuration(new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build())
                .CreateLogger());
            return loggerFactory;
        }
    }
}