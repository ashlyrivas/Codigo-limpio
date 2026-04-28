using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Codigo_Limpio.Estructural
{
    public interface ISistemaVentas
    {
        void RealizarVenta(string nombreProducto, string codigo, string precio);
    }
}
