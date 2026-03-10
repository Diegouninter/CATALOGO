using CATALOGO.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CATALOGO
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Inventario inventario = new Inventario(5);
            int opcion;

            do
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine("\n--- MENÚ DE INVENTARIO ---");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Mostrar todos los productos");
                Console.WriteLine("3. Consultar producto más caro");
                Console.WriteLine("4. Consultar producto con mayor stock");
                Console.WriteLine("5. Obtener valor total del inventario");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");
                Console.WriteLine("\n-----------------------------");
           

                string entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out opcion))
                {
                    Console.WriteLine("Opción inválida. Debe ingresar un número.");
                    continue;
                }

                switch (opcion)
                {
                    case 1: inventario.AgregarProducto(); break;
                    case 2: inventario.MostrarProductos(); break;
                    case 3: inventario.ProductoMasCaro(); break;
                    case 4: inventario.ProductoMayorStock(); break;
                    case 5: inventario.ValorTotalInventario(); break;
                    case 6: Console.WriteLine("Saliendo del sistema..."); break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

            } while (opcion != 6);
        }
    }

}



