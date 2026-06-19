using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaPolleria;

namespace SistemaPolleria
{
    public class ClaseInterfaz
    {
        public static void Interfaz()
        {
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.SetCursorPosition(0, 0);
            Console.WriteLine("                                                                                              ");
            Console.WriteLine("                           SISTEMA DE GESTIÓN DE POLLERÍA                                     ");
            Console.WriteLine("                                                                                              ");

            Console.ResetColor();

            Console.SetCursorPosition(0, 4);
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                                                                              ");
            Console.ResetColor();

            for (int i = 0; i < 25; i++)
            {
                Console.SetCursorPosition(0, 4 + i);
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.Write(" ");
                Console.ResetColor();

                Console.SetCursorPosition(93, 4 + i);
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.Write(" ");
                Console.ResetColor();
            }

            Console.SetCursorPosition(0, 29);
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                                                                              ");
            Console.ResetColor();
        }
    }
}
