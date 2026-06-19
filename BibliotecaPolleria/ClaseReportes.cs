using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaPolleria
{
    public class ClaseReportes
    {
        public static void ReporteVentas()
        {

            //ClaseInterfaz.Interfaz();
            Console.SetCursorPosition(32, 5);
            Console.Write("REPORTE DE VENTAS");
            double total = 0;
            int entregados = 0;
            for (int i = 0; i < ClasePedidos.pedidos.Count; i++)
            {
                double precio = 0;
                int cantidad = 0;
                double.TryParse(ClasePedidos.pedidos[i][5], out precio);
                int.TryParse(ClasePedidos.pedidos[i][3], out cantidad);
                total += precio * cantidad;
                if (ClasePedidos.pedidos[i][6] == "ENTREGADO")
                {
                    entregados++;
                }
            }
            Console.SetCursorPosition(20, 10);
            Console.Write("Total de pedidos: " + ClasePedidos.pedidos.Count);
            Console.SetCursorPosition(20, 12);
            Console.Write("Pedidos entregados: " + entregados);
            Console.SetCursorPosition(20, 14);
            Console.Write("Total vendido: S/ " + total);
            Console.ReadKey();
        }
    }
}
