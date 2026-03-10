using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CATALOGO.Productos.Prod;

namespace CATALOGO.Productos
{ 
    public class Inventario
    {
        private Producto[] productos;
        private int contador;

        public Inventario(int tamaño)
        {
            productos = new Producto[tamaño];
            contador = 0;
        }

        public void AgregarProducto()
        {
            if (contador < productos.Length)
            {
                int codigo;
                while (true)
                {
                    Console.Write("Ingrese código (el codigo debe ser números entero): ");
                    string entrada = Console.ReadLine();
                    if (int.TryParse(entrada, out codigo)) break;
                    Console.WriteLine("Entrada inválida. Debe ingresar un número entero.");
                }

                Console.Write("Ingrese nombre: ");
                string nombre = Console.ReadLine();

                double precio;
                while (true)
                {
                    Console.Write("Ingrese precio: ");
                    string entrada = Console.ReadLine();
                    if (double.TryParse(entrada, out precio)) break;
                    Console.WriteLine("Entrada inválida. Debe ingresar un número.");
                }

                int stock;
                while (true)
                {
                    Console.Write("Ingrese stock (número entero): ");
                    string entrada = Console.ReadLine();
                    if (int.TryParse(entrada, out stock)) break;
                    Console.WriteLine("Entrada inválida. Debe ingresar un número entero.");
                }

                productos[contador] = new Producto(codigo, nombre, precio, stock);
                contador++;
                Console.WriteLine("Producto agregado correctamente.");
            }
            else
            {
                Console.WriteLine("Inventario lleno, no se pueden agregar más productos.");
            }
        }

        public void MostrarProductos()
        {
            Console.WriteLine("\n--------------------------");
            Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");
            if (contador == 0)
            {
                Console.WriteLine("No hay productos registrados.");
                return;
            }
            for (int i = 0; i < contador; i++)
            {
                productos[i].Mostrar();
            }
        }

        public void ProductoMasCaro()
        {
            if (contador == 0)
            {
                Console.WriteLine("No hay productos en el inventario.");
                return;
            }

            Producto masCaro = productos[0];
            for (int i = 1; i < contador; i++)
            {
                if (productos[i].Precio > masCaro.Precio)
                    masCaro = productos[i];
            }
            Console.WriteLine("\nProducto más caro:");
            masCaro.Mostrar();
        }

        public void ProductoMayorStock()
        {
            if (contador == 0)
            {
                Console.WriteLine("No hay productos en el inventario.");
                return;
            }

            Producto mayorStock = productos[0];
            for (int i = 1; i < contador; i++)
            {
                if (productos[i].Stock > mayorStock.Stock)
                    mayorStock = productos[i];
            }
            Console.WriteLine("\nProducto con mayor stock:");
            mayorStock.Mostrar();
        }

        public void ValorTotalInventario()
        {
            if (contador == 0)
            {
                Console.WriteLine("No hay productos en el inventario.");
                return;
            }

            double valorTotal = 0;
            for (int i = 0; i < contador; i++)
            {
                valorTotal += productos[i].Precio * productos[i].Stock;
            }
            Console.WriteLine($"\nValor total del inventario: {valorTotal}");
        }
    }


}

