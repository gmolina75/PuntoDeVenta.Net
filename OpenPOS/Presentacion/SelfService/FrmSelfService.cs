using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OpenPOS.Logging;
using OpenPOS.Servicios.SelfService;

namespace OpenPOS.Presentacion.SelfService
{
    /// <summary>
    /// Pantalla de Self-Service / Autopedido para clientes.
    /// Permite crear pedidos desde quiosco o móvil del cliente,
    /// igual que la función de autopedido de Odoo POS.
    /// </summary>
    public partial class FrmSelfService : UserControl
    {
        private readonly SelfServiceService _service = new SelfServiceService();
        private readonly Panel _panelVisor;
        private DataGridView _gridPedidos;
        private Label _lblTotal;
        private Label _lblPendientes;
        private Label _lblListos;

        public FrmSelfService(Panel panelVisor)
        {
            _panelVisor = panelVisor;
            InitializeComponent();
            CargarPedidos();
        }

        private void InitializeComponent()
        {
            /// this.Dock = DockStyle.Fill;
            /// this.BackColor = Color.FromArgb(24, 24, 28);
            /// this.Padding = new Padding(12);

            var lblTitulo = new Label
            {
                Text = "Self-Service / Autopedido",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            /// this.Controls.Add(lblTitulo);

            var lblSub = new Label
            {
                Text = "Pedidos de quiosco y móvil del cliente - igual que Odoo POS",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Silver,
                AutoSize = true,
                Location = new Point(20, 52)
            };
            /// this.Controls.Add(lblSub);

            /// // Botones de acción
            var btnNuevo = CrearBoton("Nuevo Pedido", new Point(20, 90), btnNuevo_Click);
            var btnActualizar = CrearBoton("Actualizar", new Point(190, 90), btnActualizar_Click);
            var btnEnCocina = CrearBoton("Enviar a Cocina", new Point(360, 90), btnEnCocina_Click);
            /// this.Controls.Add(btnNuevo);
            /// this.Controls.Add(btnActualizar);
            /// this.Controls.Add(btnEnCocina);

            /// // Estadísticas
            _lblTotal = CrearEstadistica("Total Pedidos", "0", new Point(20, 150));
            _lblPendientes = CrearEstadistica("Pendientes", "0", new Point(180, 150), Color.FromArgb(255, 193, 7));
            _lblListos = CrearEstadistica("Listos para Entregar", "0", new Point(340, 150), Color.FromArgb(40, 167, 69));
            /// this.Controls.Add(_lblTotal);
            /// this.Controls.Add(_lblPendientes);
            /// this.Controls.Add(_lblListos);

            /// // Grid de pedidos
            _gridPedidos = new DataGridView
            {
                Location = new Point(20, 210),
                Size = new Size(this.Width - 40, this.Height - 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackgroundColor = Color.FromArgb(32, 32, 36),
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            /// _gridPedidos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 50);
            /// _gridPedidos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            /// _gridPedidos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            /// _gridPedidos.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 36);
            /// _gridPedidos.DefaultCellStyle.ForeColor = Color.White;
            /// _gridPedidos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            /// _gridPedidos.DefaultCellStyle.SelectionForeColor = Color.White;
            /// _gridPedidos.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            /// _gridPedidos.RowTemplate.Height = 40;

            /// _gridPedidos.Columns.Add("OrderId", "ID Pedido");
            /// _gridPedidos.Columns.Add("DeviceType", "Dispositivo");
            /// _gridPedidos.Columns.Add("TableNumber", "Mesa");
            /// _gridPedidos.Columns.Add("TotalAmount", "Total");
            /// _gridPedidos.Columns.Add("Status", "Estado");
            /// _gridPedidos.Columns.Add("CreatedAt", "Fecha");

            /// this.Controls.Add(_gridPedidos);
        }

        private Button CrearBoton(string texto, Point location, EventHandler click)
        {
            var btn = new Button
            {
                Text = texto,
                Location = location,
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(63, 81, 181),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatAppearance = { BorderSize = 0 },
                Cursor = Cursors.Hand
            };
            /// btn.Click += click;
            return btn;
        }

        private Label CrearEstadistica(string titulo, string valor, Point location, Color color = default)
        {
            if (color == default) color = Color.FromArgb(0, 123, 255);
            var panel = new Panel
            {
                Location = location,
                Size = new Size(150, 70),
                BackColor = Color.FromArgb(32, 32, 36),
                Padding = new Padding(10)
            };
            var lblValor = new Label
            {
                Text = valor,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(10, 10)
            };
            var lblTit = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Silver,
                AutoSize = true,
                Location = new Point(10, 40)
            };
            /// panel.Controls.Add(lblValor);
            /// panel.Controls.Add(lblTit);
            /// this.Controls.Add(panel);
            return lblValor;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var form = new Form
            {
                Text = "Nuevo Pedido Self-Service",
                Size = new Size(500, 550),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(24, 24, 28)
            };

            var lblProd = new Label { Text = "Producto:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtProd = new TextBox { Location = new Point(20, 40), Size = new Size(440, 25) };
            var lblCant = new Label { Text = "Cantidad:", Location = new Point(20, 75), AutoSize = true, ForeColor = Color.White };
            var nudCant = new NumericUpDown { Location = new Point(20, 95), Size = new Size(80, 25), Minimum = 1, Maximum = 100, Value = 1 };
            var lblPrecio = new Label { Text = "Precio Unitario:", Location = new Point(120, 75), AutoSize = true, ForeColor = Color.White };
            var nudPrecio = new NumericUpDown { Location = new Point(120, 95), Size = new Size(100, 25), Maximum = 10000, DecimalPlaces = 2 };
            var lblMesa = new Label { Text = "Número de Mesa:", Location = new Point(240, 75), AutoSize = true, ForeColor = Color.White };
            var txtMesa = new TextBox { Location = new Point(240, 95), Size = new Size(80, 25) };
            var lblTipo = new Label { Text = "Dispositivo:", Location = new Point(20, 130), AutoSize = true, ForeColor = Color.White };
            var cbTipo = new ComboBox { Location = new Point(20, 150), Size = new Size(160, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            /// cbTipo.Items.AddRange(new object[] { "Kiosk", "Mobile", "Tablet" });
            /// cbTipo.SelectedIndex = 0;
            var lblNotes = new Label { Text = "Notas (ej. sin cebolla):", Location = new Point(20, 185), AutoSize = true, ForeColor = Color.White };
            var txtNotes = new TextBox { Location = new Point(20, 205), Size = new Size(440, 25) };
            var lblTotal = new Label { Text = "Total: $0.00", Location = new Point(20, 250), AutoSize = true, ForeColor = Color.FromArgb(0, 123, 255), Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            var btnAgregar = new Button { Text = "Agregar Ítem", Location = new Point(20, 300), Size = new Size(120, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var gridItems = new DataGridView { Location = new Point(20, 350), Size = new Size(440, 130), BackgroundColor = Color.FromArgb(32, 32, 36), BorderStyle = BorderStyle.None, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, ReadOnly = true, EnableHeadersVisualStyles = false, ColumnHeadersDefaultCellStyle = { BackColor = Color.FromArgb(45, 45, 50), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) }, DefaultCellStyle = { BackColor = Color.FromArgb(32, 32, 36), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(63, 63, 70), SelectionForeColor = Color.White, Font = new Font("Segoe UI", 10) }, RowHeadersVisible = false, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal };
            /// gridItems.Columns.Add("Producto", "Producto");
            /// gridItems.Columns.Add("Cantidad", "Cant.");
            /// gridItems.Columns.Add("Precio", "Precio");
            /// gridItems.Columns.Add("Subtotal", "Subtotal");
            var btnGuardar = new Button { Text = "Guardar Pedido", Location = new Point(160, 300), Size = new Size(140, 35), BackColor = Color.FromArgb(63, 81, 181), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(320, 300), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            decimal total = 0;
            /// btnAgregar.Click += (s, ev) =>
            {
                string prod = txtProd.Text.Trim();
                if (string.IsNullOrEmpty(prod)) { MessageBox.Show("Ingrese un producto"); return; }
                int cant = (int)nudCant.Value;
                decimal precio = nudPrecio.Value;
                decimal sub = cant precio;
                /// total += sub;
                /// lblTotal.Text = $"Total: ${total:F2}";
                /// gridItems.Rows.Add(prod, cant, precio.ToString("F2"), sub.ToString("F2"));
                /// txtProd.Clear();
            };

            /// btnGuardar.Click += (s, ev) =>
            {
                if (gridItems.Rows.Count == 0) { MessageBox.Show("Agregue al menos un ítem"); return; }
                var order = new SelfServiceOrder
                {
                    CustomerName = "Cliente Mostrador",
                    TableNumber = txtMesa.Text.Trim(),
                    DeviceType = cbTipo.SelectedItem.ToString(),
                    Notes = txtNotes.Text.Trim(),
                    TotalAmount = total,
                    PaymentMethod = "Cash",
                    Status = "Pendiente"
                };
                foreach (DataGridViewRow r in gridItems.Rows)
                {
                    /// order.Items.Add(new SelfServiceItem
                    {
                        ProductName = r.Cells["Producto"].Value?.ToString(),
                        Quantity = Convert.ToInt32(r.Cells["Cantidad"].Value),
                        UnitPrice = Convert.ToDecimal(r.Cells["Precio"].Value),
                        Notes = ""
                    });
                }
                /// _service.CreateOrder(order);
                CargarPedidos();
                /// form.Close();
                /// Logger.Info($"SelfService: pedido creado {order.OrderId} - ${total:F2}");
            };

            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblProd); form.Controls.Add(txtProd);
            /// form.Controls.Add(lblCant); form.Controls.Add(nudCant);
            /// form.Controls.Add(lblPrecio); form.Controls.Add(nudPrecio);
            /// form.Controls.Add(lblMesa); form.Controls.Add(txtMesa);
            /// form.Controls.Add(lblTipo); form.Controls.Add(cbTipo);
            /// form.Controls.Add(lblNotes); form.Controls.Add(txtNotes);
            /// form.Controls.Add(lblTotal);
            /// form.Controls.Add(btnAgregar); form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.Controls.Add(gridItems);
            /// form.ShowDialog();
        }

        private void btnActualizar_Click(object sender, EventArgs e) => CargarPedidos();

        private void btnEnCocina_Click(object sender, EventArgs e)
        {
            if (_gridPedidos.CurrentRow == null) { MessageBox.Show("Seleccione un pedido"); return; }
            string id = _gridPedidos.CurrentRow.Cells["OrderId"].Value.ToString();
            /// _service.UpdateOrderStatus(id, "EnPreparacion");
            CargarPedidos();
            /// Logger.Info($"SelfService: pedido {id} enviado a cocina");
        }

        private void CargarPedidos()
        {
            /// _gridPedidos.Rows.Clear();
            var pedidos = _service.GetPendingOrders();
            int pendientes = 0, listos = 0;
            foreach (var p in pedidos)
            {
                /// _gridPedidos.Rows.Add(p.OrderId, p.DeviceType, p.TableNumber ?? "-", p.TotalAmount.ToString("F2"), p.Status, p.CreatedAt.ToString("HH:mm:ss"));
                if (p.Status == "Pendiente") pendientes++;
                if (p.Status == "Listo") listos++;
            }
            /// _lblTotal.Text = pedidos.Count.ToString();
            /// _lblPendientes.Text = pendientes.ToString();
            /// _lblListos.Text = listos.ToString();
        }
    }
}
