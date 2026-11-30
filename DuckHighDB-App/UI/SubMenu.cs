using DuckHighDB_App.Models;
using DuckHighDB_App.UI.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
namespace DuckHighDB_App.UI.MenuOptions
{
    public class SubMenu(string title, IMenuOptions[] subMenuOptions, ConsoleInputValidation consoleInput, TitleDisplayHelper titleHelper) : IMenuOptions
    {
        public string Title => title;
 
        public void Execute()
        {
            bool continueSubMenu = true;
            while (continueSubMenu)
            {
                Console.Clear();
                Console.WriteLine(titleHelper.CenterTitle(title));
                Console.WriteLine($"{consoleInput.N1}Välj ett av alternativen nedan:{consoleInput.N1}");
                for (int index = 0; index < subMenuOptions.Length; index++)
                {
                    Console.WriteLine($"[{index + 1}] > {subMenuOptions[index].Title}");
                }
                Console.WriteLine($"{consoleInput.N1}[{subMenuOptions.Length + 1}] > Tillbaka{consoleInput.N1}");
                int selectedSubMenu = consoleInput.ReadInteger("Ange ditt val: ", 1, subMenuOptions.Length + 1, "Ogiltigt val. Välj ett av alternativen i menyn.");
                if (selectedSubMenu == subMenuOptions.Length + 1)
                {
                    continueSubMenu = false;
                    continue;
                }
                try
                {
                    Console.Clear();
                    subMenuOptions[selectedSubMenu - 1].Execute();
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
            }
        }
    }
}
