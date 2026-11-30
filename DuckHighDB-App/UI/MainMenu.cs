using DuckHighDB_App.Models;
using DuckHighDB_App.UI.MenuOptions;
using DuckHighDB_App.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI
{
    internal class MainMenu(IMenuOptions[] menuOptions, ConsoleInputValidation consoleInput, TitleDisplayHelper titleHelper)
    {

        /// <summary>
        /// Displays the main menu.
        /// Gets SubMenu options from the provided IMenuOptions array.
        /// </summary>
        public bool Show()
        {
            Console.Clear();
            Console.WriteLine(titleHelper.CenterTitle("Huvudmeny"));

            Console.WriteLine($"{consoleInput.N1}Välj ett av alternativen nedan:{consoleInput.N1}");

            for (int index = 0; index < menuOptions.Length; index++)
            {
                Console.WriteLine($"[{index + 1}] > {menuOptions[index].Title}");
            }

            Console.WriteLine($"{consoleInput.N1}[{menuOptions.Length + 1}] > Avsluta{consoleInput.N1}");
            int selectedMainMenu = consoleInput.ReadInteger("Ange ditt val: ", 1, menuOptions.Length + 1, "Ogiltigt val. Välj ett av alternativen i menyn.");

            if (selectedMainMenu == menuOptions.Length + 1)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{consoleInput.N1}Programmet avslutas...{consoleInput.N1}");
                Console.ResetColor();
                return false;
            }

            try
            {
                Console.Clear();
                menuOptions[selectedMainMenu - 1].Execute();
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ett fel uppstod när alternativet skulle köras.");
                Console.ResetColor();

                Console.WriteLine(errorMessage);
                consoleInput.WaitForEnter();
            }

            return true;
        }
    }
}
