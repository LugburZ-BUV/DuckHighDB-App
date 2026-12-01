using DuckHighDB_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI.MenuOptions.Subjects
{
    internal class CourseOverview(string title, ConsoleInputValidation consoleInput, DuckHighDbContext dbContext) : IMenuOptions
    {
        public string Title => title;
        public void Execute()
        {
            Console.WriteLine("Aktiva kurser:");
            // Implement logic to display active courses here
        }
    }
}
