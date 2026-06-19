using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaPolleria;

namespace SistemaPolleria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClaseArchivos.LeerPedidos();
            ClaseArchivos.LeerStock();
            ClaseMenu.MenuPrincipal();
        }
    }
}
