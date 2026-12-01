using DuckHighDB_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI.MenuOptions.Subjects
{
    internal class CourseOverview(string title, ConsoleInputValidation consoleInput, DuckHighDbContext dbContext) : IMenuOptions
    {

        private const int idSpace = -6;
        private const int nameSpace = -35;
        private const int statusSpace = -12;
        private const int lineSize = 55;

        public string Title => title;
        public void Execute()
        {
            var allSubjects = dbContext.Subjects.ToList();

            CoursesIntroMessage(allSubjects);
            Console.WriteLine();

            Console.WriteLine(CourseMenu());
            int choice = consoleInput.ReadInteger("Ange ditt val: ", 1, 4, "Ogiltigt val. Välj ett av alternativen i menyn.");

            if (choice == 4)
            {
                return; // Return to main menu
            }

            (string listType, IEnumerable<Subject> subjectsToDisplay) = choice switch
            {
                1 => ("aktiva kurser", allSubjects.Where(s => s.IsActive)),
                2 => ("inaktiva kurser", allSubjects.Where(s => !s.IsActive)),
                3 => ("alla kurser", allSubjects)
            };

            DisplayAllCourses(subjectsToDisplay, listType);

            consoleInput.WaitForEnter($"{consoleInput.N1}Tryck på enter för att gå tillbaka till menyn.");


            // Implement logic to display active courses here
        }

        /// <summary>
        /// Prints the total amount of subjects in the database, and how many are active/inactive
        /// </summary>
        /// <param name="allSubjects">The list of subjects to count</param>
        public void CoursesIntroMessage(IEnumerable<Subject> allSubjects)
        {
            int totalCoursesCount = allSubjects.Count();
            int activeCoursesCount = allSubjects.Count(s => s.IsActive);
            int inactiveCoursesCount = allSubjects.Count(s => !s.IsActive);

            Console.WriteLine("Det finns " + totalCoursesCount + " kurser totalt.");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(activeCoursesCount);
            Console.ResetColor();
            Console.Write(" aktiva kurser och ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(inactiveCoursesCount);
            Console.ResetColor();
            Console.Write(" inaktiva kurser." + consoleInput.N1);
        }

        /// <summary>
        /// Stringbuilder for the course menu options.
        /// </summary>
        /// <returns></returns>
        static StringBuilder CourseMenu()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Välj ett alternativ:");
            sb.AppendLine("[1] Visa aktiva kurser");
            sb.AppendLine("[2] Visa inaktiva kurser");
            sb.AppendLine("[3] Visa alla kurser");
            sb.AppendLine();
            sb.AppendLine("[4] Tillbaka till huvudmenyn");
            return sb;
        }

        /// <summary>
        /// Displays the submitted list of subjects, indicating whether each course is active or inactive.
        /// </summary>
        /// <param name="subjectsToDisplay">List of subjects to display.</param>
        /// <param name="listType">The type of course list to display.</param>
        public void DisplayAllCourses(IEnumerable<Subject> subjectsToDisplay, string listType)
        {
            Console.Clear();
            Console.WriteLine($"Alla {listType}:");
            Console.WriteLine($"{consoleInput.N1}{"ID",idSpace} {"Kursnamn",nameSpace} {"Status",statusSpace}");
            Console.WriteLine(new string('-', lineSize));

            foreach (var subject in subjectsToDisplay)
            {
                string status = subject.IsActive ? "Aktiv" : "Inaktiv";
                Console.WriteLine($"{subject.SubjectId,idSpace} {subject.Name,nameSpace} {status,statusSpace}");
            }
        }

        //public void DisplayActiveCourses(IEnumerable<Subject> allSubjects)
        //{
        //    Console.WriteLine("Aktiva kurser:");
        //    foreach (var subject in allSubjects.Where(s => s.IsActive))
        //    {
        //        Console.WriteLine($"- {subject.Name}");
        //    }
        //}

        //public void DisplayInactiveCourses(IEnumerable<Subject> allSubjects)
        //{
        //    Console.WriteLine("Inaktiva kurser:");
        //    foreach (var subject in allSubjects.Where(s => !s.IsActive))
        //    {
        //        Console.WriteLine($"- {subject.Name}");
        //    }
        //}

    }
}
