#region Using Statements
using System;
using System.Collections.Generic;
using System.Linq;
#endregion

namespace My_Megis
{
    /// <summary>
    /// The main class.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            using var game = new My_Megis();
            game.Run();
        }
    }
}
