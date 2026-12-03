using DuckHighDB_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI.Helpers
{
    public class StudentNoteHelper(ConsoleInputValidation consoleInput, DuckHighDbContext dbContext)
    {
        /// <summary>
        /// Displays the available notes for the selected student.
        /// Ordered by the date they were added, with the most recent note displayed first.
        /// </summary>
        public void DisplayStudentNotes(Student student)
        {

            var notes = dbContext.StudentNotes
                .Include(n => n.NoteType)
                .Include(n => n.Employee)
                .Where(n => n.StudentId == student.StudentId)
                .OrderByDescending(n => n.AddedDate)
                .ToList();

            Console.Clear();
            Console.WriteLine($"Anteckningar för {student.FirstName} {student.LastName}:{consoleInput.N1}");
            if (notes == null || notes.Count == 0)
            {
                Console.WriteLine("Inga anteckningar hittades för denna elev.");
            }
            else 
            {
                foreach (var note in notes)
                {
                    PrintNote(note);
                }
            }

            Console.WriteLine(AddNoteOptionMenu());
            int choice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, 2, "Ogiltigt val.");

            if (choice == 1)
            {
                AddNote(student);
                consoleInput.WaitForEnter();
                return;
            }

            return;
            

        }

        /// <summary>
        /// Stringbuilder for the option to add a note or go back.
        /// </summary>
        /// <returns></returns>
        static StringBuilder AddNoteOptionMenu()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"[{1}] > Lägg till anteckning");
            sb.AppendLine($"[{2}] > Tillbaka");
            return sb;
        }

        /// <summary>
        /// Takes user input to add a new note to the selected student.
        /// </summary>
        /// <param name="student"></param>
        void AddNote(Student student)
        {
            EmployeeDisplayHelper emp = new(consoleInput, dbContext);

            Console.Clear();
            Console.WriteLine($"Lägg till anteckning för {student.FirstName} {student.LastName}:{consoleInput.N1}");

            //NOTE TYPE
            Console.WriteLine("Välj typ av anteckning:");

            var noteTypes = dbContext.NoteTypes.ToList();

            for (int i = 0; i < noteTypes.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] > {noteTypes[i].Name}");
            }

            int typeChoice = consoleInput.ReadInteger($"{consoleInput.N1}Ange val: ", 1, noteTypes.Count, "Ogiltigt val.");

            var selectedType = noteTypes[typeChoice - 1]; //This is the noteType to add.
            //NOTE TYPE


            //COMMENT
            string comment = consoleInput.ReadText("Skriv din kommentar: ", 500); //This is the comment to add.
            //COMMENT


            //EMPLOYEE
            var employees = emp.DisplayAllEmployees();

            int empChoice = consoleInput.ReadInteger("Ange index för anställd: ", 1, employees.Count, "Ogiltligt val. Ange giltligt index.");
            var selectedEmployee = employees[empChoice - 1]; //This is the employee to add.
            //ENPLOYEE


            var newNote = new StudentNote
            {
                StudentId = student.StudentId,
                NoteTypeId = selectedType.NoteTypeId,
                Comment = comment,
                AddedDate = DateTime.Now,
                EmployeeId = selectedEmployee.EmployeeId
            };
            dbContext.StudentNotes.Add(newNote);
            dbContext.SaveChanges();
            Console.WriteLine($"{consoleInput.N1}Anteckningen har lagts till:");
            PrintNote(newNote);
        }

        /// <summary>
        /// Prints the given note with color for NoteType and formatted for readability.
        /// </summary>
        /// <param name="note"></param>
        private void PrintNote(StudentNote note) 
        {
            //Change the console color based on the note type for better visibility
            Console.ForegroundColor = note.NoteType.Name.ToLower() switch
            {
                "varning" => ConsoleColor.Red,
                "frånvaro" => ConsoleColor.Yellow,
                "beröm" => ConsoleColor.Green,
                _ => ConsoleColor.Cyan //Default color for other note types
            };

            Console.Write($"[{note.NoteType.Name}] ");
            Console.ResetColor();
            Console.WriteLine($"({note.AddedDate:yyyy-MM-dd} - {note.Employee.FirstName} {note.Employee.LastName})");
            Console.WriteLine($"{note.Comment}{consoleInput.N1}");
        }
    }
}
