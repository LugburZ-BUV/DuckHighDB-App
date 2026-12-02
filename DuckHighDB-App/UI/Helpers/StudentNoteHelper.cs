using DuckHighDB_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI.Helpers
{
    internal class StudentNoteHelper(ConsoleInputValidation consoleInput, DuckHighDbContext dbContext)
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
                return;
            }
            foreach (var note in notes)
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
}
