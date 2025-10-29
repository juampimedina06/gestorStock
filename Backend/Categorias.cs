using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend
{
    public class Categorias
    {
        public DataTable ListaDT { get; set; } = new DataTable();

        public Categorias()
        {
            ListaDT.TableName = "Categorias";
            //Esto es para que el id se incremente solo profe :D
            DataColumn colId = new DataColumn("Id", typeof(int));
            colId.AutoIncrement = true;
            colId.AutoIncrementSeed = 1;
            colId.AutoIncrementStep = 1;
            colId.ReadOnly = true;
            colId.Unique = true;
            ListaDT.Columns.Add(colId);

            ListaDT.Columns.Add("Nombre");
            LeerArchivo();

            if (ListaDT.Rows.Count == 0)
            {
                CategoriasDefecto();
            }

        }

        public void CategoriasDefecto()
        {
            InsertCategoria(new Categoria() { Nombre = "Deportes" });
            InsertCategoria(new Categoria() { Nombre = "Tecnología" });
            InsertCategoria(new Categoria() { Nombre = "Hogar" });
            InsertCategoria(new Categoria() { Nombre = "Moda" });
            InsertCategoria(new Categoria() { Nombre = "Libros" });
        }

        public void LeerArchivo()
        {
            if (System.IO.File.Exists("Categorias.xml"))
            {
                ListaDT.ReadXml("Categorias.xml");
            }
        }

        public void InsertCategoria(Categoria aCaategoria)
        {
            ListaDT.Rows.Add();
            int NuevoRenglon = ListaDT.Rows.Count - 1;
            ListaDT.Rows[NuevoRenglon]["Nombre"] = aCaategoria.Nombre;
            ListaDT.WriteXml("Categorias.xml");
        }

        public bool ExisteCategoria(string nombre)
        {
            foreach (DataRow fila in ListaDT.Rows)
            {
                if (fila["Nombre"].ToString() == nombre)
                {
                    return true;
                }
            }
            return false;
        }

        public Categoria BuscarCategoria(string aNombre)
        {
            foreach (DataRow fila in ListaDT.Rows)
            {
                if (fila["Nombre"].ToString() == aNombre)
                {
                    return new Categoria
                    {
                        Id = Convert.ToInt32(fila["Id"]),
                        Nombre = fila["Nombre"].ToString(),
                    };
                }
            }

            return null;
        }

        public bool Eliminar(string nombre)
        {
            foreach (DataRow fila in ListaDT.Rows)
            {
                if (fila["Nombre"].ToString() == nombre)
                {
                    ListaDT.Rows.Remove(fila);
                    return true;
                }
            }
            return false;
        }
    }
}
