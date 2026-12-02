using DuckHighDB_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DuckHighDB_App.UI.MenuOptions.Staff
{
    internal class EmployeeOverview(string title, ConsoleInputValidation consoleInput, DuckHighDbContext dbContext) : IMenuOptions
    {

        private const int indexSpace = -10;
        private const int idSpace = -6;
        private const int departmentSpace = -30;
        private const int totalEmployeesSpace = -16;
        private const int teacherCountSpace = -15;
        private const int lineSize = 100;
        private const int centerSpace = -4;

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
                DisplayAllEmployees(employees);
                consoleInput.WaitForEnter("Tryck på enter för att gå tillbaka.");
            }
            else if (choice == 1)
            {
                Console.Clear();
                DisplayAllDepartments(departments);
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
                    DisplayAllEmployees(employeesInDepartment);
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

        /// <summary>
        /// Displays all departments in a list, with number of employees and number of teachers.
        /// </summary>
        /// <param name="departments"></param>
        public void DisplayAllDepartments(IEnumerable<Department> departments)
        {
            Console.WriteLine(@$"{consoleInput.N1}{"Index", indexSpace} {"ID", idSpace} {"Avdelning",departmentSpace} {"Anställda",totalEmployeesSpace -2} {"Lärare",teacherCountSpace}");
            Console.WriteLine(new string('-', lineSize));
            int index = 1;

            foreach (var dept in departments)
            {
                int teacherCount = dept.Employees.Count(e => e.Position.Name.Equals("Lärare", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine($"{index++, indexSpace} {dept.DepartmentId, idSpace} {dept.Name,departmentSpace + centerSpace} {dept.Employees.Count, totalEmployeesSpace} {teacherCount,teacherCountSpace}");
            }
        }

        /// <summary>
        /// Displays all employees from the submitted list.
        /// </summary>
        /// <param name="employees"></param>
        public void DisplayAllEmployees(IEnumerable<Employee> employees)
        {
            Console.WriteLine(@$"{consoleInput.N1}{"ID",idSpace} {"Namn",departmentSpace} {"Avdelning",departmentSpace} {"Befattning",teacherCountSpace}");
            Console.WriteLine(new string('-', lineSize));
            foreach (var employee in employees)
            {
                Console.WriteLine($"{employee.EmployeeId,idSpace} {employee.FirstName + " " + employee.LastName,departmentSpace} {employee.Department.Name,departmentSpace} {employee.Position.Name,teacherCountSpace}");
            }
            Console.WriteLine();
        }


    }
}
