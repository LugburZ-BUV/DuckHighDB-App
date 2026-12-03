using DuckHighDB_App.UI.Helpers;
using DuckHighDB_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Azure.Core;

namespace DuckHighDB_App.UI.MenuOptions.Students
{
    public class UpdateStudent(string title, ConsoleInputValidation consoleInput, DuckHighDbContext dbContext, StudentDisplayHelper studentDisplayHelper) :IMenuOptions
    {
        public string Title => title;

        /// <summary>
        /// Color to mark the data that has changed.
        /// </summary>
        private const ConsoleColor updateColor = ConsoleColor.Green;

        public void Execute() 
        {
            var sortedStudents = studentDisplayHelper.SortAndDisplay(dbContext.Students);

            Console.WriteLine($"{consoleInput.N1}Ange index för att uppdatera elevinformation." +
                $"{consoleInput.N1}Email-adressen uppdateras automatiskt utefter för- och efternamn." +
                $"{consoleInput.N1}{consoleInput.N1}[{sortedStudents.Count + 1}] > Tillbaka");

            int choice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, sortedStudents.Count + 1, "Ogiltigt val. Ange giltigt index.");

            if (choice == sortedStudents.Count + 1)
            {
                return;
            }

            var selectedStudent = sortedStudents[choice - 1];

            bool updating = true;
            while(updating)
            {
                Console.Clear();
                UpdateStudentMenu(selectedStudent);

                int updateChoice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, 5, "Ogiltigt val. Ange giltigt index.");
                switch (updateChoice)
                {
                    case 1:
                        selectedStudent.FirstName = consoleInput.ReadText("Ange nytt förnamn: ");
                        selectedStudent.Email = GenerateEmail(selectedStudent.FirstName, selectedStudent.LastName, selectedStudent.StudentId);
                        continue;
                    case 2:
                        selectedStudent.LastName = consoleInput.ReadText("Ange nytt efternamn: ");
                        selectedStudent.Email = GenerateEmail(selectedStudent.FirstName, selectedStudent.LastName, selectedStudent.StudentId);
                        continue;
                    case 3:
                        selectedStudent.Gender = SelectGender();
                        continue;
                    case 4:
                        selectedStudent.Ssn = consoleInput.ReadSsn("Ange nytt personnummer: ");
                        continue;
                    case 5:
                        updating = false;
                        break;
                }

                if (!dbContext.ChangeTracker.HasChanges()) return;
               
                Console.Clear();
                PrintConfirmSummary(selectedStudent);

                int saveChoice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, 2, "Ogiltigt val.");

                if (saveChoice == 1)
                {
                    dbContext.SaveChanges();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Uppgifterna för {selectedStudent.FirstName} {selectedStudent.LastName} har uppdaterats!");
                    Console.ResetColor();
                }
                else
                {
                    dbContext.Entry(selectedStudent).Reload();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{consoleInput.N1}Ändringarna ångrades och sparades inte.");
                    Console.ResetColor();
                }

                consoleInput.WaitForEnter();
            }
        }

        /// <summary>
        /// Method to return a string that matches the constraint in the database.
        /// </summary>
        /// <returns></returns>
        private string SelectGender()
        {
            Console.WriteLine($"{consoleInput.N1}Välj kön:");
            Console.WriteLine("[1] > Man");
            Console.WriteLine("[2] > Kvinna");
            Console.WriteLine("[3] > Annat");

            int choice = consoleInput.ReadInteger("Ange val: ", 1, 3, "Ogiltigt val.");
            return choice switch
            {
                1 => "Man",
                2 => "Kvinna",
                _ => "Annat"
            };
        }

        /// <summary>
        /// Methodthat shows current student info with index.
        /// </summary>
        /// <param name="selectedStudent"></param>
        /// <returns></returns>
        private void UpdateStudentMenu(Student student)
        {
            var entry = dbContext.Entry(student);

            PrintText("[1] > Förnamn: ", student.FirstName, entry.Property(s => s.FirstName).IsModified);
            PrintText("[2] > Efternamn: ", student.LastName, entry.Property(s => s.LastName).IsModified);
            PrintText("[3] > Kön: ", student.Gender, entry.Property(s => s.Gender).IsModified);
            PrintText("[4] > Personnummer: ", student.Ssn, entry.Property(s => s.Ssn).IsModified);
            Console.WriteLine($"{consoleInput.N1}[5] > Gå vidare");
        }

        /// <summary>
        /// StringBuilder to display the updated student information.
        /// </summary>
        /// <param name="selectedStudent"></param>
        /// <returns></returns>
        private void PrintConfirmSummary(Student student)
        {
            var entry = dbContext.Entry(student);

            Console.WriteLine("Sammanfattning av ändringar:");
            PrintText("Förnamn: ", student.FirstName, entry.Property(s => s.FirstName).IsModified);
            PrintText("Efternamn: ", student.LastName, entry.Property(s => s.LastName).IsModified);
            PrintText("Kön: ", student.Gender, entry.Property(s => s.Gender).IsModified);
            PrintText("Personnummer: ", student.Ssn, entry.Property(s => s.Ssn).IsModified);
            PrintText("Email-adress: ", student.Email, entry.Property(s => s.Email).IsModified);
            Console.WriteLine("""

                Vill du spara ändringarna?
                [1] > Ja, spara ändringarna
                [2] > Nej, ångra och gå tillbaka
                
                """);
        }

        /// <summary>
        /// Generates a new email-address based on the first name, last name, and ID of the student.
        /// </summary>
        /// <returns></returns>
        private static string GenerateEmail(string firstName, string lastName, int studentId)
        {
            string cleanFirst = AntiSwedish(firstName.Trim());
            string cleanLast = AntiSwedish(lastName.Trim());

            string firstPart = cleanFirst.Length >= 3 ? cleanFirst[..3] : cleanFirst;

            string lastPart = cleanLast.Length >= 3 ? cleanLast[^3..] : cleanLast;

            return $"{firstPart}{lastPart}{studentId}@ankeborg.se".ToLower();
        }

        /// <summary>
        /// Replaces Swedish letters with english a-z.
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static string AntiSwedish(string text)
        {
            return text.ToLower()
                .Replace("å", "a")
                .Replace("ä", "a")
                .Replace("ö", "o")
                .Replace(" ", "")
                .Replace("-", "");
        }

        /// <summary>
        /// Changes and prints the entered text in a new color.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="value"></param>
        /// <param name="isModified"></param>
        private static void PrintText(string text, string value, bool isModified)
        {
            Console.Write(text);
            if(isModified)
            {
                Console.ForegroundColor = updateColor;
            }
            Console.WriteLine(value);
            Console.ResetColor();
        }
    }
}
