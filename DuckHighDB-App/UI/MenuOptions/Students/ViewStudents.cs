using DuckHighDB_App.Models;
using DuckHighDB_App.UI.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.Arm;
using System.Text;

namespace DuckHighDB_App.UI.MenuOptions.Students
{
    internal class ViewStudents(string title, ConsoleInputValidation consoleInput, DuckHighDbContext dbContext, StudentDisplayHelper studentHelper) : IMenuOptions
    {

        public string Title => title;

        /// <summary>
        /// Displays either all the students or all available classes, prompts the user to select one,
        /// and displays all students assigned to the selected class.
        /// </summary>
        public void Execute()
        {

            Console.WriteLine(StudentMenu());

            int choice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, 3, "Ogiltigt val. Ange ett giltigt val.");

            if (choice == 3)
            {
                return;
            }
            else if (choice == 1)
            {
                var students = dbContext.Students.Include(s => s.Classes);
                studentHelper.ShowNoteOption(studentHelper.SortAndDisplay(students));
                return;
            }

            Console.Clear();
            var classes = dbContext.Classes
                .OrderBy(c => c.Name)
                .ToList();


            Console.WriteLine($"Välj en klass för att se eleverna:{consoleInput.N1}");
            for (int i = 0; i < classes.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] > {classes[i].Name} ({classes[i].SchoolYear})");
            }
            Console.WriteLine();

            choice = consoleInput.ReadInteger("Ange ditt val: ", 1, classes.Count, "Ogiltigt val.");
            var selectedClass = classes[choice - 1];

            var studentsInClass = dbContext.Students
            .Include(s => s.Classes)
            .Where(s => s.Classes.Any(c => c.ClassId == selectedClass.ClassId));

            studentHelper.ShowNoteOption(studentHelper.SortAndDisplay(studentsInClass));
        }

        /// <summary>
        /// StringBuilder for the Student menu.
        /// </summary>
        private StringBuilder StudentMenu()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{consoleInput.N1}Välj ett alternativ:");
            sb.AppendLine($"{consoleInput.N1}[1] > Visa alla elever");
            sb.AppendLine($"[2] > Visa alla klasser");
            sb.AppendLine();
            sb.AppendLine($"{consoleInput.N1}[3] > Tillbaka");
            return sb;
        }
    }
}
