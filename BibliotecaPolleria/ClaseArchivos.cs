using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaPolleria
{
    public class ClaseArchivos
    {
        private static string rutaPedidos = "Pedidos.txt";
        private static string rutaStock = "Stock.txt";

        public static void GuardarTodosPedidos()
        {
            StreamWriter sw = new StreamWriter(rutaPedidos, false);

            foreach (string[] pedido in ClasePedidos.pedidos)
            {
                sw.WriteLine(string.Join("|", pedido));
            }

            sw.Close();
        }

        public static void LeerPedidos()
        {
            if (!File.Exists(rutaPedidos))
            {
                return;
            }

            ClasePedidos.pedidos.Clear();

            StreamReader sr = new StreamReader(rutaPedidos);

            while (!sr.EndOfStream)
            {
                string linea = sr.ReadLine();

                if (string.IsNullOrWhiteSpace(linea))
                    continue;

                string[] datos = linea.Split('|');
                ClasePedidos.pedidos.Add(datos);
            }

            sr.Close();

            ClasePedidos.contPedidos = ClasePedidos.pedidos.Count;
        }

        public static void GuardarStock()
        {
            StreamWriter sw = new StreamWriter(rutaStock, false);
            sw.WriteLine(ClasePedidos.stockPollos);
            sw.WriteLine(ClasePedidos.contPedidos);
            sw.Close();
        }

        public static void LeerStock()
        {
            if (!File.Exists(rutaStock))
            {
                return;
            }

            StreamReader sr = new StreamReader(rutaStock);

            double stock;
            if (double.TryParse(sr.ReadLine(), out stock))
            {
                ClasePedidos.stockPollos = stock;
            }

            int contador;
            if (int.TryParse(sr.ReadLine(), out contador))
            {
                ClasePedidos.contPedidos = contador;
            }

            sr.Close();
        }
    }
}