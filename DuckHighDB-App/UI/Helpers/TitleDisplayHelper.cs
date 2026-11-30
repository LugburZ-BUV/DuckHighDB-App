using DuckHighDB_App.UI.MenuOptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DuckHighDB_App.UI.Helpers
{
    public class TitleDisplayHelper (ConsoleInputValidation consoleInput)
    {
        /// <summary>
        /// Centers the provided string and adds a border across the width of the screen below and above.
        /// </summary>
        /// <returns>The border + Title as a string.</returns>
        public string CenterTitle(string title)
        {
            int width = Console.WindowWidth;
            string nl = consoleInput.N1;
            string border = new('=', width);

            if (title.Length >= width)
            {
                return border + nl + title + nl + border; // If the title is longer than the width, return it as is.
            }

            int leftSpacers = (width - title.Length) / 2;
            int rightSpacers = width - title.Length - leftSpacers;

            return border + nl + new string(' ', leftSpacers) + title + new string(' ', rightSpacers) + nl + border + nl;
        }
    }
}
