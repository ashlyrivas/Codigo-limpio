using Codigo_Limpio.Estructural;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codigo_Limpio
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE VENTAS (ADAPTER PATTERN) ===");

            // 1. Inicializamos el sistema viejo y el adaptador
            InventarioProveedor sistemaViejo = new InventarioProveedor();
            ISistemaVentas ventaModerna = new VentaAdapter(sistemaViejo);

            // 2. Entrada de datos por consola
            Console.Write("Nombre del producto: ");
            string nombre = Console.ReadLine();

            Console.Write("Código del producto: ");
            string codigo = Console.ReadLine();

            Console.Write("Precio del producto: ");
            string precio = Console.ReadLine();

            // 3. Ejecutamos mediante el adaptador
            ventaModerna.RealizarVenta(nombre, codigo, precio);

            Console.WriteLine("\nPresione cualquier tecla para finalizar...");
            Console.ReadKey();
        }
    }
}