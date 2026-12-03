using DuckHighDB_App.Models;
using DuckHighDB_App.UI;
using DuckHighDB_App.UI.Helpers;
using DuckHighDB_App.UI.MenuOptions;
using DuckHighDB_App.UI.MenuOptions.Staff;
using DuckHighDB_App.UI.MenuOptions.Students;
using DuckHighDB_App.UI.MenuOptions.Subjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DuckHighDB_App
{
    internal class Program
    {
        static void Main()
        {

            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<DuckHighDbContext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));

            DuckHighDbContext dbContext = new(optionsBuilder.Options);

            ConsoleInputValidation consoleInput = new();

            TitleDisplayHelper titleHelper = new(consoleInput);

            StudentNoteHelper studentNoteHelper = new(consoleInput, dbContext);

            StudentDisplayHelper studentDisplayHelper = new(consoleInput, studentNoteHelper);


            IMenuOptions[] staffOptions = [
                new EmployeeOverview("Avdelningar & Anställda", consoleInput, dbContext),
                new AddEmployee("Lägg till ny anställd", consoleInput, dbContext),
            ];

            IMenuOptions[] studentOptions = [
                new UpdateStudent("Uppdatera Elevinformation", consoleInput, dbContext, studentDisplayHelper),
                new ViewStudents("Klasser & Elever", consoleInput, dbContext, studentDisplayHelper),
            ];
            
            IMenuOptions[] subjectOptions = [
                new CourseOverview("Visa kurser", consoleInput, dbContext)
            ];

            IMenuOptions[] options = [
            new SubMenu("Anställda", staffOptions, consoleInput, titleHelper),
            new SubMenu("Elever", studentOptions, consoleInput, titleHelper),
            new SubMenu("Kurser", subjectOptions, consoleInput, titleHelper),
            ];


            MainMenu mainMenu = new(options, consoleInput, titleHelper);

            while (mainMenu.Show());
        }
    }
}
