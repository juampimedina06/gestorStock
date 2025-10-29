using Backend;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestorStock
{
    public partial class Form1 : Form
    {
        Productos ListaProductos { get; set; } = new Productos();
        Categorias ListaCategorias { get; set; } = new Categorias();
        public Form1()
        {
            InitializeComponent();
            dgProductos.DataSource = ListaProductos.ListaDT;
            dgCategorias.DataSource = ListaCategorias.ListaDT;
            comboCategorias.DataSource = ListaCategorias.ListaDT;
            comboCategorias.DisplayMember = "Nombre";
            comboCategorias.ValueMember = "Id";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtCantidad.Text) ||
                string.IsNullOrWhiteSpace(txtTipo.Text))
            {
                MessageBox.Show("Por favor, completá todos los campos antes de continuar.",
                                "Campos incompletos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPrecio.Text, out int precio) || precio <= 0)
            {
                MessageBox.Show("El precio debe ser un número mayor que cero.",
                                "Precio inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad < 0)
            {
                MessageBox.Show("La cantidad debe ser un número entero válido.",
                                "Cantidad inválida",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtCantidad.Focus();
                return;
            }

            string codigo = txtCodigo.Text.Trim();
            string categoriaSeleccionada = comboCategorias.Text;
            string nombre = txtNombre.Text.Trim();
            string tipo = txtTipo.Text.Trim();

            if (ListaProductos.ExisteCodigo(codigo))
            {
                MessageBox.Show($"Ya existe un producto con el código '{codigo}'.",
                                "Código duplicado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            Producto nuevoProducto = new Producto();
            nuevoProducto.Agregar(
                codigo,
                nombre,
                precio,
                cantidad,
                tipo,
                categoriaSeleccionada
            );

            ListaProductos.InsertProducto(nuevoProducto);

            MessageBox.Show("Producto agregado correctamente.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtTipo.Clear();
            comboCategorias.SelectedIndex = -1;
            txtCodigo.Focus();   
            txtNombreCategoria.Clear();
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarProducto.Text))
            {
                MessageBox.Show("Por favor, ingresá un código de producto para buscar.",
                                "Código requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            
                Producto productoBuscado = ListaProductos.Buscar(txtBuscarProducto.Text.Trim());

                if (productoBuscado != null)
                {

                // Mostramos SOLO el producto encontrado en el DataGrid
                DataTable tablaResultado = new DataTable();
                tablaResultado.Columns.Add("Id");
                tablaResultado.Columns.Add("Codigo");
                tablaResultado.Columns.Add("Nombre");
                tablaResultado.Columns.Add("Categoria");
                tablaResultado.Columns.Add("Precio");
                tablaResultado.Columns.Add("Cantidad");
                tablaResultado.Columns.Add("Tipo");

                tablaResultado.Rows.Add(
                    productoBuscado.Id,
                    productoBuscado.Codigo,
                    productoBuscado.Nombre,
                    productoBuscado.Categoria,
                    productoBuscado.Precio,
                    productoBuscado.Cantidad,
                    productoBuscado.Tipo
                );

                dgProductos.DataSource = tablaResultado;
            }
            else
                {
                    MessageBox.Show("No existe ningún producto con ese código.",
                                    "Producto no encontrado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    txtCodigo.SelectAll();
                    txtCodigo.Focus();
                }
            }

        private void button1_Click(object sender, EventArgs e)
        {
            dgProductos.DataSource = ListaProductos.ListaDT;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            dgCategorias.DataSource = ListaCategorias.ListaDT;

        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscarProducto.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Por favor, ingresá el código del producto que querés eliminar.",
                                "Código requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtBuscarProducto.Focus();
                return;
            }

            DialogResult confirmar = MessageBox.Show(
                $"¿Seguro que querés eliminar el producto con código '{codigo}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmar == DialogResult.Yes)
            {
                bool eliminado = ListaProductos.Eliminar(codigo);

                if (eliminado)
                {
                    MessageBox.Show("Producto eliminado correctamente.",
                                    "Éxito",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    dgProductos.DataSource = null;
                    dgProductos.DataSource = ListaProductos.ListaDT;

                }
                else
                {
                    MessageBox.Show("No se encontró ningún producto con ese código.",
                                    "Producto no encontrado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCargarCategoria_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCategoria.Text))
          
            {
                MessageBox.Show("Por favor, Ingrese el Nombre de la categoria antes de continuar.",
                                "Campos incompletos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            string nombreCategoria = txtNombreCategoria.Text;

            if (ListaCategorias.ExisteCategoria(nombreCategoria))
            {
                MessageBox.Show($"Ya existe una Categoria con el nombre '{nombreCategoria}'.",
                                "Código duplicado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return;
            }

            Categoria nuevaCategoria = new Categoria();
            nuevaCategoria.Agregar(nombreCategoria);

            ListaCategorias.InsertCategoria(nuevaCategoria);

            MessageBox.Show("Categoria agregada correctamente.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            LimpiarCampos();
        }

        private void txtBuscarCategoria_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscarCategoria_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarCategoria.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre de la categoria que quiera buscar.",
                                "Código requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtBuscarCategoria.Focus();
                return;
            }

            Categoria categoriaBuscada = ListaCategorias.BuscarCategoria(txtBuscarCategoria.Text);

            if(categoriaBuscada != null)
            {
                DataTable tablaFiltrada = ListaCategorias.ListaDT.Clone();

                DataRow fila = tablaFiltrada.NewRow();
                fila["Id"] = categoriaBuscada.Id;
                fila["Nombre"] = categoriaBuscada.Nombre;
                tablaFiltrada.Rows.Add(fila);

                dgCategorias.DataSource = tablaFiltrada;
            }
            else
            {
                MessageBox.Show("No existe ningúna categoria con ese nombre.",
                                "Categoria no encontrada",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                txtBuscarCategoria.SelectAll();
                txtBuscarCategoria.Focus();
            }

        }

        private void btnEliminarCategoria_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscarCategoria.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Por favor, ingresá el nombre del producto que querés eliminar.",
                                "Código requerido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                txtBuscarCategoria.Focus();
                return;
            }

            DialogResult confirmar = MessageBox.Show(
                $"¿Seguro que querés eliminar el producto con código '{nombre}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmar == DialogResult.Yes)
            {
                bool eliminado = ListaCategorias.Eliminar(nombre);

                if (eliminado)
                {
                    MessageBox.Show("Categoria eliminada correctamente.",
                                    "Éxito",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    dgCategorias.DataSource = null;
                    dgCategorias.DataSource = ListaProductos.ListaDT;

                }
                else
                {
                    MessageBox.Show("No se encontró ningúna categoria con ese nombre.",
                                    "Producto no encontrado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
        }
    }
    }

