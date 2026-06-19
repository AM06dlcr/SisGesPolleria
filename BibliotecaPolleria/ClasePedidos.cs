using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaPolleria
{
    public class ClasePedidos
    {
        public static List<string[]> pedidos = new List<string[]>();
        public static int contPedidos = 0;
        public static double stockPollos = 50;

        public static void RegistrarPedido()
        {

            Console.SetCursorPosition(10, 9);
            string mesa = ClaseValidaciones.ValidarSoloNumeros("Número de mesa: ");

            Console.SetCursorPosition(10, 11);
            Console.WriteLine("TIPO DE PEDIDO");

            Console.SetCursorPosition(10, 13);
            Console.WriteLine("1. 1/4 Pollo              - S/18");

            Console.SetCursorPosition(10, 14);
            Console.WriteLine("2. 1/2 Pollo              - S/35");

            Console.SetCursorPosition(10, 15);
            Console.WriteLine("3. Pollo Entero           - S/70");

            Console.SetCursorPosition(10, 16);
            Console.WriteLine("4. Combo 1/2 Familiar     - S/45");

            Console.SetCursorPosition(10, 17);
            Console.WriteLine("5. Combo Entero Familiar  - S/85");

            Console.SetCursorPosition(10, 18);
            Console.WriteLine("6. Combo Duo              - S/80");

            Console.SetCursorPosition(10, 19);
            Console.WriteLine("7. Combo Mega Familiar    - S/145");

            Console.SetCursorPosition(10, 21);
            string opcion;
            int opcionNum;
            int xOpcion = 10;
            int yOpcion = 21;
            do
            {
                Console.SetCursorPosition(xOpcion, yOpcion);
                Console.Write(new string(' ', 60));
                Console.SetCursorPosition(xOpcion, yOpcion);
                opcion = ClaseValidaciones.ValidarSoloNumeros("Seleccione opción: ", 1, 1);
                int.TryParse(opcion, out opcionNum);

                if (opcionNum < 1 || opcionNum > 7)
                {
                    Console.SetCursorPosition(xOpcion, yOpcion + 1);
                    Console.Write("Opción inválida, ingrese un número del 1 al 7...");
                    Console.ReadKey();
                    Console.SetCursorPosition(xOpcion, yOpcion + 1);
                    Console.Write(new string(' ', 60));
                }
            }
            while (opcionNum < 1 || opcionNum > 7);

            string tipo = "";
            double precio = 0;
            double consumoPollo = 0; // cuánto pollo entero consume este tipo de pedido

            switch (opcion)
            {
                case "1":
                    tipo = "1/4 Pollo";
                    precio = 18;
                    consumoPollo = 0.25;
                    break;

                case "2":
                    tipo = "1/2 Pollo";
                    precio = 35;
                    consumoPollo = 0.5;
                    break;

                case "3":
                    tipo = "Pollo Entero";
                    precio = 70;
                    consumoPollo = 1;
                    break;

                case "4":
                    tipo = "Combo 1/2 Familiar";
                    precio = 45;
                    consumoPollo = 0.5;
                    break;

                case "5":
                    tipo = "Combo Entero Familiar";
                    precio = 85;
                    consumoPollo = 1;
                    break;

                case "6":
                    tipo = "Combo Duo";
                    precio = 80;
                    consumoPollo = 1;
                    break;

                case "7":
                    tipo = "Combo Mega Familiar";
                    precio = 145;
                    consumoPollo = 2;
                    break;
            }

            Console.SetCursorPosition(10, 23);
            string cantidad = ClaseValidaciones.ValidarSoloNumeros("Cantidad: ");

            Console.SetCursorPosition(10, 25);
            string guarnicion = ClaseValidaciones.ValidarSoloLetras("Guarnición: ");

            int cantidadNum = 0;
            int.TryParse(cantidad, out cantidadNum);

            // Stock total que consume el pedido = consumo por unidad * cantidad pedida
            double totalConsumo = consumoPollo * cantidadNum;

            string[] nuevoPedido = new string[7];
            contPedidos++;
            nuevoPedido[0] = contPedidos.ToString();
            nuevoPedido[1] = mesa;
            nuevoPedido[2] = tipo;
            nuevoPedido[3] = cantidad;
            nuevoPedido[4] = guarnicion;
            nuevoPedido[5] = precio.ToString();
            nuevoPedido[6] = "EN PREPARACIÓN";

            pedidos.Add(nuevoPedido);

            stockPollos -= totalConsumo;
            ClaseArchivos.GuardarTodosPedidos();
            ClaseArchivos.GuardarStock();

            Console.SetCursorPosition(10, 28);
            Console.WriteLine("Pedido registrado correctamente...");

            // Alerta inmediata si el stock queda bajo tras este pedido
            if (stockPollos <= 5)
            {
                Console.SetCursorPosition(10, 29);
                Console.WriteLine("ALERTA: Stock de pollo bajo (" + stockPollos + " disponibles)");
            }

            Console.ReadKey();
        }

        public static void MostrarPedidos()
        {

            //ClaseInterfaz.Interfaz();

            Console.SetCursorPosition(33, 5);
            Console.Write("LISTA DE PEDIDOS");

            Console.SetCursorPosition(5, 8);
            Console.Write("ID");

            Console.SetCursorPosition(12, 8);
            Console.Write("MESA");

            Console.SetCursorPosition(22, 8);
            Console.Write("TIPO");

            Console.SetCursorPosition(42, 8);
            Console.Write("CANT.");

            Console.SetCursorPosition(52, 8);
            Console.Write("GUARNICIÓN");

            Console.SetCursorPosition(70, 8);
            Console.Write("ESTADO");

            int y = 10;

            for (int i = 0; i < pedidos.Count; i++)
            {
                Console.SetCursorPosition(5, y);
                Console.Write(pedidos[i][0]);

                Console.SetCursorPosition(12, y);
                Console.Write(pedidos[i][1]);

                Console.SetCursorPosition(22, y);
                Console.Write(pedidos[i][2]);

                Console.SetCursorPosition(42, y);
                Console.Write(pedidos[i][3]);

                Console.SetCursorPosition(52, y);
                Console.Write(pedidos[i][4]);

                Console.SetCursorPosition(70, y);
                Console.Write(pedidos[i][6]);

                y++;
            }

            Console.ReadKey();
        }

        public static void CambiarEstado()
        {

            //ClaseInterfaz.Interfaz();

            Console.SetCursorPosition(30, 5);
            Console.Write("CAMBIAR ESTADO DEL PEDIDO");

            Console.SetCursorPosition(10, 9);
            string id = ClaseValidaciones.ValidarSoloNumeros("Ingrese ID del pedido: ");

            int pos = -1;
            for (int i = 0; i < pedidos.Count; i++)
            {
                if (pedidos[i][0] == id)
                {
                    pos = i;
                    break;
                }
            }
            if (pos == -1)
            {
                Console.SetCursorPosition(10, 12);
                Console.Write("Pedido no encontrado...");
                Console.ReadKey();
                return;
            }
            Console.SetCursorPosition(10, 12);
            Console.WriteLine("1. EN PREPARACIÓN");

            Console.SetCursorPosition(10, 13);
            Console.WriteLine("2. LISTO");

            Console.SetCursorPosition(10, 14);
            Console.WriteLine("3. ENTREGADO");

            Console.SetCursorPosition(10, 16);
            string estado = ClaseValidaciones.ValidarSoloNumeros("Seleccione estado: ", 1, 1);

            switch (estado)
            {
                case "1":
                    pedidos[pos][6] = "EN PREPARACIÓN";
                    break;

                case "2":
                    pedidos[pos][6] = "LISTO";
                    break;

                case "3":
                    pedidos[pos][6] = "ENTREGADO";
                    break;
            }
            ClaseArchivos.GuardarTodosPedidos();
            Console.SetCursorPosition(10, 19);
            Console.Write("Estado actualizado...");

            Console.ReadKey();
        }
        public static void VerStock()
        {

            //ClaseInterfaz.Interfaz();

            Console.SetCursorPosition(35, 5);
            Console.Write("STOCK DE POLLOS");

            Console.SetCursorPosition(30, 10);
            Console.Write("Stock disponible: " + stockPollos + " pollos");

            if (stockPollos <= 5)
            {
                Console.SetCursorPosition(30, 13);
                Console.Write("ALERTA: STOCK BAJO");
            }

            Console.ReadKey();
        }
        public static void OrdenarPedidosPorMesa()
        {
            int n = pedidos.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    int mesaActual;
                    int mesaSiguiente;

                    int.TryParse(pedidos[j][1], out mesaActual);
                    int.TryParse(pedidos[j + 1][1], out mesaSiguiente);

                    if (mesaActual > mesaSiguiente)
                    {
                        string[] temporal = pedidos[j];
                        pedidos[j] = pedidos[j + 1];
                        pedidos[j + 1] = temporal;
                    }
                }
            }

            Console.SetCursorPosition(30, 5);
            Console.Write("PEDIDOS ORDENADOS POR MESA");

            Console.SetCursorPosition(10, 8);
            Console.Write("La lista de pedidos fue ordenada correctamente...");

            Console.ReadKey();
        }
    }
}
