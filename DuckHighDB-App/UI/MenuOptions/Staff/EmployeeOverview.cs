using DuckHighDB_App.Models;
using DuckHighDB_App.UI.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DuckHighDB_App.UI.MenuOptions.Staff
{
    internal class EmployeeOverview(string title, ConsoleInputValidation consoleInput, DuckHighDbContext dbContext) : IMenuOptions
    {
        EmployeeDisplayHelper emp = new(consoleInput, dbContext);
        public string Title => title;

        public void Execute()
        {
            var departments = dbContext.Departments
                .Include(d => d.Employees)
                    .ThenInclude(e => e.Position)
                .OrderBy(d => d.DepartmentId)
                .ToList();

            Console.WriteLine(EmployeeMenu());
            int choice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, 3, "Ogiltigt val. Ange ett giltigt val.");

            if (choice == 3)
            {
                return; 
            }
            else if (choice == 2)
            {
                Console.Clear();
                var employees = dbContext.Employees
                    .Include(e => e.Department)
                    .Include(e => e.Position)
                    .OrderBy(e => e.Department.Name)
                    .ToList();
                emp.DisplayAllEmployees(employees);
                consoleInput.WaitForEnter("Tryck på enter för att gå tillbaka.");
            }
            else if (choice == 1)
            {
                Console.Clear();
                emp.DisplayAllDepartments(departments);
                Console.WriteLine($"{consoleInput.N1}Ange index for att se avdelingens anställda.{consoleInput.N1}{consoleInput.N1}[{departments.Count + 1}] > Tillbaka");
                choice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, departments.Count + 2, "Ogiltigt val. Ange giltigt index.");
                if (choice == departments.Count + 1)
                {
                    return;
                }
                else
                {
                    var selectedDepartment = departments[choice - 1];
                    var employeesInDepartment = dbContext.Employees
                        .Include(e => e.Department)
                        .Include(e => e.Position)
                        .Where(e => e.DepartmentId == selectedDepartment.DepartmentId)
                        .OrderBy(e => e.Position.Name)
                        .ToList();
                    emp.DisplayAllEmployees(employeesInDepartment);
                    consoleInput.WaitForEnter("Tryck på enter för att gå tillbaka.");
                }
            }
        }


        /// <summary>
        /// Stringbuilder for the employee menu options.
        /// </summary>
        /// <returns></returns>
        static StringBuilder EmployeeMenu()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Välj ett alternativ:");
            sb.AppendLine("[1] Visa avdelningar");
            sb.AppendLine("[2] Visa anställda");
            sb.AppendLine();
            sb.AppendLine("[3] Tillbaka till huvudmenyn");
            return sb;
        }




    }
}
