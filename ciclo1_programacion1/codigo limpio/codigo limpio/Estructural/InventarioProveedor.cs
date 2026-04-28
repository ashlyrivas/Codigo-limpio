using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codigo_Limpio.Estructural
{
    public class InventarioProveedor
    {
        public void RegistrarVentaLegacy(int codigoProducto, decimal precioNeto)
        {
            Console.WriteLine($"[PROVEEDOR] Registro Exitoso -> ID: {codigoProducto} | Precio: ${precioNeto}");
        }
    }
}