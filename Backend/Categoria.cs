using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public void Agregar( string aNombre)
        {
            Nombre = aNombre;
        }
    }
}
