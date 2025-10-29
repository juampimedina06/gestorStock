using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Backend
{
    public class Productos
    {
        public DataTable ListaDT { get; set; } = new DataTable();
        public Productos() {

            ListaDT.TableName = "Productos";
            //Esto es para que el id se incremente solo profe :D
            DataColumn colId = new DataColumn("Id", typeof(int));
            colId.AutoIncrement = true;
            colId.AutoIncrementSeed = 1;
            colId.AutoIncrementStep = 1;
            colId.ReadOnly = true;
            colId.Unique = true;
            ListaDT.Columns.Add(colId);

            ListaDT.Columns.Add("Codigo");
            ListaDT.Columns.Add("Nombre");
            ListaDT.Columns.Add("Categoria");
            ListaDT.Columns.Add("Precio", typeof(int));
            ListaDT.Columns.Add("Cantidad",typeof(int));
            ListaDT.Columns.Add("Tipo");
            LeerArchivo();
        }

        public void LeerArchivo()
        {
            if (System.IO.File.Exists("Productos.xml"))
            {
                ListaDT.ReadXml("Productos.xml");
            }
        }

        public void InsertProducto(Producto aProducto)
        {
            ListaDT.Rows.Add();
            int NuevoRenglon = ListaDT.Rows.Count - 1;
            ListaDT.Rows[NuevoRenglon]["Codigo"] = aProducto.Codigo;
            ListaDT.Rows[NuevoRenglon]["Nombre"] = aProducto.Nombre;
            ListaDT.Rows[NuevoRenglon]["Categoria"] = aProducto.Categoria;
            ListaDT.Rows[NuevoRenglon]["Precio"] = aProducto.Precio;
            ListaDT.Rows[NuevoRenglon]["Cantidad"] = aProducto.Cantidad;
            ListaDT.Rows[NuevoRenglon]["Tipo"] = aProducto.Tipo;

            ListaDT.WriteXml("Productos.xml");
           
        }

        public Producto Buscar(string aCodigo)
        {
            foreach (DataRow fila in ListaDT.Rows)
            {
                if (fila["Codigo"].ToString() == aCodigo)
                {
                    return new Producto
                    {
                        Id = Convert.ToInt32(fila["Id"]),
                        Codigo = fila["Codigo"].ToString(),
                        Nombre = fila["Nombre"].ToString(),
                        Categoria = fila["Categoria"].ToString(),
                        Precio = fila["Precio"] != DBNull.Value ? Convert.ToInt32(fila["Precio"]) : 0,
                        Cantidad = Convert.ToInt32(fila["Cantidad"]),
                        Tipo = fila["Tipo"].ToString()
                    };
                }
            }

            return null;
        }

        public bool Eliminar(string codigo)
        {
            foreach (DataRow fila in ListaDT.Rows)
            {
                if (fila["Codigo"].ToString() == codigo)
                {
                    ListaDT.Rows.Remove(fila);
                    return true;
                }
            }
            return false;
        }

        public bool ExisteCodigo(string codigo)
        {
            foreach (DataRow fila in ListaDT.Rows)
            {
                if (fila["Codigo"].ToString() == codigo)
                {
                    return true;
                }
            }
            return false;
        }



    }
}
