using DuckHighDB_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI.Helpers
{
    internal class StudentDisplayHelper(ConsoleInputValidation consoleInput, DuckHighDbContext dbContext)
    {
        private const int indexSpace = -10;
        private const int idSpace = -6;
        private const int firstNameSpace = -15;
        private const int lastNameSpace = -15;
        private const int ssnSpace = -17;
        private const int classSpace = -8;
        private const int emailSpace = -30;
        private const int lineSize = 105;


        /// <summary>
        /// Prompts the user to select a property and direction for sorting the students,
        /// displays the sorted students, and waits for the user to press Enter.
        /// Students can be sorted by first name or last name in ascending or descending order.
        /// </summary>
        /// <param name="students">The students to sort and display.</param>
        public void SortAndDisplay(IQueryable<Student> students)
        {
            students = students.Include(s => s.StudentNotes);

            Console.Write(BuildSortMenu());
            var sortChoice = consoleInput.ReadInteger("Ange ditt val: ", 1, 2, "Ogiltigt val. Välj 1 eller 2.");

            Console.Write(BuildDirMenu());
            var dirChoice = consoleInput.ReadInteger("Ange ditt val: ", 1, 2, "Ogiltigt val. Välj 1 eller 2.");

            if (sortChoice == 1)
            {
                students = dirChoice == 1 ? students.OrderBy(s => s.FirstName) : students.OrderByDescending(s => s.FirstName);
            }
            else
            {
                students = dirChoice == 1 ? students.OrderBy(s => s.LastName) : students.OrderByDescending(s => s.LastName);
            }

            var sortedStudents = students.ToList();

            DisplayStudents(sortedStudents);
            Console.WriteLine();
            ShowNoteOption(sortedStudents);
            consoleInput.WaitForEnter();
        }

        /// <summary>
        /// Displays the specified students in a formatted table, including their ID,
        /// first name, last name, class, ssn, email address, and number of notes.
        /// Students without an assigned class are displayed as "N/A".
        /// </summary>
        /// <param name="students">The students to display.</param>
        void DisplayStudents(IEnumerable<Student> students)
        {

            Console.WriteLine($"{consoleInput.N1}{"Index",indexSpace} {"ID",idSpace} {"Förnamn",firstNameSpace} {"Efternamn",lastNameSpace} {"Personnummer",ssnSpace} {"Klass",classSpace} {"E-post",emailSpace + 5} {"Anteckningar"}");
            Console.WriteLine(new string('-', lineSize));
            int index = 1;
            foreach (var student in students)
            {
                var className = student.Classes.FirstOrDefault()?.Name ?? "N/A";
                Console.WriteLine($"{index++,indexSpace} {student.StudentId,idSpace} {student.FirstName,firstNameSpace} {student.LastName,lastNameSpace} {student.Ssn,ssnSpace} {className,classSpace} {student.Email,emailSpace} {student.StudentNotes.Count}");
            }
        }

        /// <summary>
        /// Option to see notes for a student or return to previous menu.
        /// </summary>
        /// <param name="students"></param>
        void ShowNoteOption(List<Student> students) 
        {
            Console.Write(BuildNoteMenu(students));
            int choice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, students.Count + 1, "Ogiltigt val.");

            if (choice == students.Count + 1) 
            {
                return;
            }

            var studentNoteHelper = new StudentNoteHelper(consoleInput, dbContext);

            var selectedStudent = students[choice - 1];
            studentNoteHelper.DisplayStudentNotes(selectedStudent);
        }


        /// <summary>
        /// Stringbuilder for the sorting menu.
        /// </summary>
        /// <returns></returns>
        static StringBuilder BuildSortMenu()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Hur vill du sortera eleverna?");
            sb.AppendLine();
            sb.AppendLine("[1] > Sortera efter Förnamn");
            sb.AppendLine("[2] > Sortera efter Efternamn");
            sb.AppendLine();
            return sb;
        }


        /// <summary>
        /// Stringbuilder for the sorting direction menu.
        /// </summary>
        /// <returns></returns>
        static StringBuilder BuildDirMenu()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Vilken sorteringsordning vill du använda?");
            sb.AppendLine();
            sb.AppendLine("[1] > Stigande: A-Ö");
            sb.AppendLine("[2] > Fallande: Ö-A");
            sb.AppendLine();
            return sb;
        }

        /// <summary>
        /// Stringbuilder for the option to show the notes for the selected student.
        /// </summary>
        /// <returns></returns>
        private StringBuilder BuildNoteMenu(List<Student> students)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Ange index för att se elevens anteckningar");
            sb.AppendLine();
            sb.AppendLine($"[{students.Count +1}] > Tillbaka");
            sb.AppendLine();
            return sb;
        }
    }
}
