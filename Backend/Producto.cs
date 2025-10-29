using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend
{
    public class Producto
    { 
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Precio { get; set; }
        public int Cantidad { get; set; }
        public string Tipo { get; set; }

        public string Categoria { get; set; }

        public void Agregar(
            string aCodigo, 
            string aNombre, 
            int aPrecio, 
            int aCantidad, 
            string aTipo,
            string aCategoria)
        {
            Codigo = aCodigo;
            Nombre = aNombre;
            Precio = Convert.ToInt32(aPrecio);
            Cantidad = Convert.ToInt32(aCantidad);
            Tipo = aTipo;
            Categoria = aCategoria;
        }
    }
}
