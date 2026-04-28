using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codigo_Limpio.Estructural
{
    public class VentaAdapter : ISistemaVentas
    {
        private readonly InventarioProveedor _proveedor;

        public VentaAdapter(InventarioProveedor proveedor)
        {
            _proveedor = proveedor;
        }

        public void RealizarVenta(string nombreProducto, string codigo, string precio)
        {
            if (int.TryParse(codigo, out int id) &&
                decimal.TryParse(precio, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal p))
            {
                _proveedor.RegistrarVentaLegacy(id, p);
            }
            else
            {
                Console.WriteLine("Error: Datos de venta inválidos.");
            }
        }
    }
}