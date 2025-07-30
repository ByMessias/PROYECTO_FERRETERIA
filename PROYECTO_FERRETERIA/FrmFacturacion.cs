// Requiere: MaterialSkin2, SQL Server
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PROYECTO_FERRETERIA
{
    public partial class FrmFacturacion : MaterialForm
    {
        private SqlConnection conexion = new SqlConnection("Data Source=DESKTOP-I6R9N97\\SQLEXPRESS;Initial Catalog=dbFerreteria;Integrated Security=True");
        private DataTable tablaFactura = new DataTable();
        private int clienteIdSeleccionado = 0;

        private MaterialTextBox txtBuscarCliente;
        private MaterialButton btnBuscarCliente;
        private Label lblCliente;
        private MaterialTextBox txtBuscarProducto;
        private MaterialButton btnBuscarProducto;
        private DataGridView dgvDetalleFactura;
        private MaterialTextBox txtSubtotal;
        private MaterialTextBox txtItbis;
        private MaterialTextBox txtDescuento;
        private MaterialTextBox txtTotal;
        private ComboBox cbMetodoPago;
        private MaterialButton btnProcesarFactura;

        public FrmFacturacion()
        {
            InitializeComponent();
            var skinManager = MaterialSkinManager.Instance;
            skinManager.AddFormToManage(this);
            skinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            skinManager.ColorScheme = new ColorScheme(Primary.Blue600, Primary.Blue700, Primary.Blue200, Accent.LightBlue200, TextShade.WHITE);

            this.WindowState = FormWindowState.Maximized;
            InicializarControles();
            InicializarTabla();
        }

        private void InicializarControles()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                ColumnStyles = { new ColumnStyle(SizeType.Percent, 70), new ColumnStyle(SizeType.Percent, 30) }
            };

            // Panel izquierdo (cliente, producto, tabla, métodos)
            var leftPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true };

            txtBuscarCliente = new MaterialTextBox { Hint = "Buscar cliente", Width = 400 };
            btnBuscarCliente = new MaterialButton { Text = "BUSCAR" };
            btnBuscarCliente.Click += btnBuscarCliente_Click;

            var clientePanel = new FlowLayoutPanel { Width = 600, FlowDirection = FlowDirection.LeftToRight };
            clientePanel.Controls.Add(txtBuscarCliente);
            clientePanel.Controls.Add(btnBuscarCliente);

            lblCliente = new Label { Text = "Cliente: -", AutoSize = true, Padding = new Padding(5) };

            txtBuscarProducto = new MaterialTextBox { Hint = "Buscar producto", Width = 400 };
            btnBuscarProducto = new MaterialButton { Text = "AGREGAR" };
            btnBuscarProducto.Click += btnBuscarProducto_Click;

            var productoPanel = new FlowLayoutPanel { Width = 600, FlowDirection = FlowDirection.LeftToRight };
            productoPanel.Controls.Add(txtBuscarProducto);
            productoPanel.Controls.Add(btnBuscarProducto);

            dgvDetalleFactura = new DataGridView { Width = 800, Height = 350, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            cbMetodoPago = new ComboBox { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cbMetodoPago.Items.AddRange(new[] { "Efectivo", "Tarjeta", "Transferencia" });
            cbMetodoPago.SelectedIndex = 0;

            btnProcesarFactura = new MaterialButton { Text = "PROCESAR FACTURA" };
            btnProcesarFactura.Click += btnProcesarFactura_Click;

            leftPanel.Controls.Add(clientePanel);
            leftPanel.Controls.Add(lblCliente);
            leftPanel.Controls.Add(productoPanel);
            leftPanel.Controls.Add(dgvDetalleFactura);
            leftPanel.Controls.Add(cbMetodoPago);
            leftPanel.Controls.Add(btnProcesarFactura);

            // Panel derecho (totales)
            var rightPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true };

            txtSubtotal = new MaterialTextBox { Hint = "Subtotal", Width = 250, ReadOnly = true, Text = "$0.00" };
            txtItbis = new MaterialTextBox { Hint = "ITBIS", Width = 250, ReadOnly = true, Text = "$0.00" };
            txtDescuento = new MaterialTextBox { Hint = "Descuento %", Width = 250, Text = "0" };
            txtTotal = new MaterialTextBox { Hint = "Total", Width = 250, ReadOnly = true, Text = "$0.00" };

            rightPanel.Controls.Add(txtSubtotal);
            rightPanel.Controls.Add(txtItbis);
            rightPanel.Controls.Add(txtDescuento);
            rightPanel.Controls.Add(txtTotal);

            mainLayout.Controls.Add(leftPanel, 0, 0);
            mainLayout.Controls.Add(rightPanel, 1, 0);

            this.Controls.Add(mainLayout);
        }

        private void InicializarTabla()
        {
            tablaFactura.Columns.Add("ProductoID", typeof(int));
            tablaFactura.Columns.Add("Nombre", typeof(string));
            tablaFactura.Columns.Add("Cantidad", typeof(int));
            tablaFactura.Columns.Add("Precio", typeof(decimal));
            tablaFactura.Columns.Add("Descuento", typeof(decimal));
            tablaFactura.Columns.Add("ITBIS", typeof(decimal));
            tablaFactura.Columns.Add("Subtotal", typeof(decimal));
            dgvDetalleFactura.DataSource = tablaFactura;
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            conexion.Open();
            var cmd = new SqlCommand("SELECT TOP 1 cliente_id, cliente_nombre + ' ' + cliente_apellido AS Nombre, cliente_cedula, cliente_correo_electronico FROM clientes WHERE cliente_nombre + ' ' + cliente_apellido LIKE @busqueda", conexion);
            cmd.Parameters.AddWithValue("@busqueda", "%" + txtBuscarCliente.Text + "%");
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                clienteIdSeleccionado = reader.GetInt32(0);
                lblCliente.Text = $"Cliente: {reader.GetString(1)}  Cédula: {reader.GetString(2)}  Correo: {reader.GetString(3)}";
            }
            else
            {
                MessageBox.Show("Cliente no encontrado.");
            }
            conexion.Close();
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            conexion.Open();
            var cmd = new SqlCommand("SELECT TOP 1 producto_id, producto_nombre, producto_precio FROM productos WHERE producto_nombre LIKE @busqueda", conexion);
            cmd.Parameters.AddWithValue("@busqueda", "%" + txtBuscarProducto.Text + "%");
            var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int productoId = reader.GetInt32(0);
                string nombre = reader.GetString(1);
                decimal precio = Convert.ToDecimal(reader[2]);
                decimal itbis = Math.Round(precio * 0.18m, 2);

                // Verifica si el producto ya está en la tabla
                DataRow existente = tablaFactura.Select($"ProductoID = {productoId}").FirstOrDefault();
                if (existente != null)
                {
                    int cantidadActual = Convert.ToInt32(existente["Cantidad"]);
                    cantidadActual++;
                    existente["Cantidad"] = cantidadActual;
                    existente["ITBIS"] = itbis * cantidadActual;
                    existente["Subtotal"] = (precio + itbis - Convert.ToDecimal(existente["Descuento"])) * cantidadActual;
                }
                else
                {
                    int cantidad = 1;
                    decimal descuento = 0;
                    decimal subtotal = (precio + itbis - descuento) * cantidad;
                    tablaFactura.Rows.Add(productoId, nombre, cantidad, precio, descuento, itbis, subtotal);
                }

                CalcularTotales();
            }
            else
            {
                MessageBox.Show("Producto no encontrado.");
            }
            conexion.Close();
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;
            decimal itbis = 0;
            foreach (DataRow fila in tablaFactura.Rows)
            {
                subtotal += Convert.ToDecimal(fila["Subtotal"]);
                itbis += Convert.ToDecimal(fila["ITBIS"]);
            }
            txtSubtotal.Text = subtotal.ToString("C");
            txtItbis.Text = itbis.ToString("C");
            decimal descuentoGlobal = Convert.ToDecimal(string.IsNullOrWhiteSpace(txtDescuento.Text) ? "0" : txtDescuento.Text);
            decimal totalFinal = subtotal - (subtotal * descuentoGlobal / 100);
            txtTotal.Text = totalFinal.ToString("C");
        }

        private void btnProcesarFactura_Click(object sender, EventArgs e)
        {
            if (clienteIdSeleccionado == 0 || tablaFactura.Rows.Count == 0)
            {
                MessageBox.Show("Debes seleccionar un cliente y al menos un producto.");
                return;
            }

            conexion.Open();
            var trans = conexion.BeginTransaction();
            try
            {
                var cmdFactura = new SqlCommand("INSERT INTO facturas (factura_fecha_emision, cliente_id, factura_descuento, factura_monto_total, factura_forma_pago) OUTPUT INSERTED.factura_id VALUES (@fecha, @cliente, @descuento, @total, @forma)", conexion, trans);
                cmdFactura.Parameters.AddWithValue("@fecha", DateTime.Now);
                cmdFactura.Parameters.AddWithValue("@cliente", clienteIdSeleccionado);
                cmdFactura.Parameters.AddWithValue("@descuento", Convert.ToDecimal(txtDescuento.Text));
                cmdFactura.Parameters.AddWithValue("@total", Convert.ToDecimal(txtTotal.Text.Replace("$", "")));
                cmdFactura.Parameters.AddWithValue("@forma", cbMetodoPago.Text);
                int facturaId = (int)cmdFactura.ExecuteScalar();

                foreach (DataRow fila in tablaFactura.Rows)
                {
                    var cmdDetalle = new SqlCommand("INSERT INTO detalle_factura (factura_id, producto_id, detalle_cantidad, detalle_precio_unitario) VALUES (@factura, @producto, @cantidad, @precio)", conexion, trans);
                    cmdDetalle.Parameters.AddWithValue("@factura", facturaId);
                    cmdDetalle.Parameters.AddWithValue("@producto", fila["ProductoID"]);
                    cmdDetalle.Parameters.AddWithValue("@cantidad", fila["Cantidad"]);
                    cmdDetalle.Parameters.AddWithValue("@precio", fila["Precio"]);
                    cmdDetalle.ExecuteNonQuery();
                }

                trans.Commit();
                MessageBox.Show("Factura procesada correctamente.");
                tablaFactura.Clear();
                CalcularTotales();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Error al procesar factura: " + ex.Message);
            }
            conexion.Close();
        }
    }
}
