using DuckHighDB_App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI.Helpers
{

    internal class EmployeeDisplayHelper(ConsoleInputValidation consoleInput, DuckHighDbContext dbContext)
    {
        private const int indexSpace = -10;
        private const int idSpace = -6;
        private const int departmentSpace = -30;
        private const int totalEmployeesSpace = -16;
        private const int teacherCountSpace = -15;
        private const int lineSize = 100;
        private const int centerSpace = -4;

        /// <summary>
        /// Displays all departments in a list, with number of employees and number of teachers.
        /// </summary>
        /// <param name="departments"></param>
        public void DisplayAllDepartments(IEnumerable<Department> departments)
        {
            Console.WriteLine(@$"{consoleInput.N1}{"Index",indexSpace} {"ID",idSpace} {"Avdelning",departmentSpace} {"Anställda",totalEmployeesSpace - 2} {"Lärare",teacherCountSpace}");
            Console.WriteLine(new string('-', lineSize));
            
            int index = 1;

            foreach (var dept in departments)
            {
                int teacherCount = dept.Employees.Count(e => e.Position.Name.Equals("Lärare", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine($"{index++,indexSpace} {dept.DepartmentId,idSpace} {dept.Name,departmentSpace + centerSpace} {dept.Employees.Count,totalEmployeesSpace} {teacherCount,teacherCountSpace}");
            }
        }

        /// <summary>
        /// Displays all employees from the submitted list.
        /// </summary>
        /// <param name="employees"></param>
        public List<Employee> DisplayAllEmployees(IEnumerable<Employee>? employees = null)
        {
           var employeeList = employees?.ToList() ??dbContext.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .OrderBy(e => e.LastName)
                .ToList();

            Console.WriteLine(@$"{consoleInput.N1}{"Index",indexSpace}{"ID",idSpace} {"Namn",departmentSpace} {"Avdelning",departmentSpace} {"Befattning",teacherCountSpace}");
            Console.WriteLine(new string('-', lineSize));
            int index = 1;
            foreach (var employee in employeeList)
            {
                Console.WriteLine($"{index++,indexSpace} {employee.EmployeeId,idSpace} {employee.FirstName + " " + employee.LastName,departmentSpace} {employee.Department.Name,departmentSpace} {employee.Position.Name,teacherCountSpace}");
            }
            Console.WriteLine();

            return employeeList;
        }
    }
}
