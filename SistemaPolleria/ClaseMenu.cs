using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaPolleria;

namespace SistemaPolleria
{
    public class ClaseMenu
    {
        public static void MenuPrincipal()
        {
            string[] menu =
            {
                "REGISTRAR",
                "MOSTRAR PEDIDOS",
                "ORDENAR",
                "CAMBIAR ESTADO",
                "VER STOCK",
                "REPORTES",
                "SALIR"
            };

            int indice = 0;
            ConsoleKey tecla;

            do
            {
                Console.Clear();
                ClaseInterfaz.Interfaz();

                int left = 2;

                for (int i = 0; i < menu.Length; i++)
                {
                    Console.SetCursorPosition(left, 3);

                    if (i == indice)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write(" " + menu[i] + " ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write(" " + menu[i] + " ");
                    }

                    left += menu[i].Length + 3;
                }

                tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.RightArrow)
                    indice = (indice + 1) % menu.Length;

                else if (tecla == ConsoleKey.LeftArrow)
                    indice = (indice - 1 + menu.Length) % menu.Length;

                else if (tecla == ConsoleKey.Enter)
                {
                    switch (indice)
                    {
                        case 0:
                            Console.Clear();
                            ClaseInterfaz.Interfaz();
                            ClasePedidos.RegistrarPedido();
                            break;

                        case 1:
                            Console.Clear();
                            ClaseInterfaz.Interfaz();
                            ClasePedidos.MostrarPedidos();
                            break;

                        case 2:
                            Console.Clear();
                            ClaseInterfaz.Interfaz();
                            ClasePedidos.OrdenarPedidosPorMesa();
                            break;

                        case 3:
                            Console.Clear();
                            ClaseInterfaz.Interfaz();
                            ClasePedidos.CambiarEstado();
                            break;

                        case 4:
                            Console.Clear();
                            ClaseInterfaz.Interfaz();
                            ClasePedidos.VerStock();
                            break;

                        case 5:
                            Console.Clear();
                            ClaseInterfaz.Interfaz();
                            ClaseReportes.ReporteVentas();
                            break;

                        case 6:
                            Console.Clear();
                            ClaseInterfaz.Interfaz();
                            Environment.Exit(0);
                            break;
                    }
                }

            } while (tecla != ConsoleKey.Escape);
        }

    }
}
