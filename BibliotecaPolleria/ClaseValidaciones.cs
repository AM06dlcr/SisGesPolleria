using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaPolleria
{
    public class ClaseValidaciones
    {
        public static string ValidarSoloNumeros(
 string mensaje,
 int minLen = 1,
 int maxLen = 50)
        {
            string valor;
            bool valido;

            int x = Console.CursorLeft;
            int y = Console.CursorTop;

            do
            {
                Console.SetCursorPosition(x, y);

                Console.Write(
                    new string(' ', 60)
                );

                Console.SetCursorPosition(x, y);

                Console.Write(mensaje);

                valor = Console.ReadLine();

                valido =
                    valor.All(char.IsDigit)
                    &&
                    valor.Length >= minLen
                    &&
                    valor.Length <= maxLen;

                if (!valido)
                {
                    Console.SetCursorPosition(x,y + 1);
                    Console.Write(
                        "Dato inválido...");

                    Console.ReadKey();
                    Console.SetCursorPosition(x,y + 1);
                    Console.Write(
                        new string(' ', 60)
                    );
                }
            }
            while (!valido);

            return valor;
        }
        public static string ValidarSoloLetras(
string mensaje)
        {
            string valor;

            int x = Console.CursorLeft;
            int y = Console.CursorTop;

            do
            {
                Console.SetCursorPosition(x, y);

                Console.Write(
                    new string(' ', 60)
                );

                Console.SetCursorPosition(x, y);

                Console.Write(mensaje);

                valor = Console.ReadLine();

                if (
                    !valor.All(
                        c =>
                        char.IsLetter(c)
                        ||
                        c == ' '
                    )
                )
                {
                    Console.SetCursorPosition(
                        x,
                        y + 1
                    );

                    Console.Write(
                        "Solo puede ingresar letras..."
                    );

                    Console.ReadKey();

                    Console.SetCursorPosition(
                        x,
                        y + 1
                    );

                    Console.Write(
                        new string(' ', 60)
                    );
                }

            }
            while (
                !valor.All(
                    c =>
                    char.IsLetter(c)
                    ||
                    c == ' '
                )
            );

            return valor;
        }
    }
}
