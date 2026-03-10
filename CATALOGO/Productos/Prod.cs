using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CATALOGO.Productos
{
    internal class Prod
    {
        public class Producto
        {
            public int Codigo { get; set; }
            public string Nombre { get; set; }
            public double Precio { get; set; }
            public int Stock { get; set; }

            public Producto(int codigo, string nombre, double precio, int stock)
            {
                Codigo = codigo;
                Nombre = nombre;
                Precio = precio;
                Stock = stock;
            }

            public void Mostrar()
            {
                Console.WriteLine($"Código: {Codigo}, Nombre: {Nombre}, Precio: {Precio}, Stock: {Stock}");
            }
        }
    }
}
