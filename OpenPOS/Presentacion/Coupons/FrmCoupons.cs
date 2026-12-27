using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OpenPOS.Logging;
using OpenPOS.Servicios.Coupons;

namespace OpenPOS.Presentacion.Coupons
{
    /// <summary>
    /// Pantalla de Cupones de Descuento.
    /// Permite crear, validar y aplicar cupones de descuento,
    /// igual que Odoo POS con cupones.
    /// </summary>
    public partial class FrmCoupons : UserControl
    {
        private readonly CouponService _service = new CouponService();
        private DataGridView _gridCupones;
        private Label _lblTotalCupones;
        private Label _lblDescuentoTotal;

        public FrmCoupons()
        {
            /// this.Dock = DockStyle.Fill;
            /// this.BackColor = Color.FromArgb(24, 24, 28);
            /// this.Padding = new Padding(12);
            InitializeComponent();
            CargarCupones();
        }

        private void InitializeComponent()
        {
            var lblTitulo = new Label
            {
                Text = "Cupones de Descuento",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            /// this.Controls.Add(lblTitulo);

            var lblSub = new Label
            {
                Text = "Cree, valide y aplique cupones de descuento - igual que Odoo POS",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Silver,
                AutoSize = true,
                Location = new Point(20, 52)
            };
            /// this.Controls.Add(lblSub);

            var btnCrear = CrearBoton("Crear Cupón", new Point(20, 90), btnCrear_Click);
            var btnValidar = CrearBoton("Validar Cupón", new Point(190, 90), btnValidar_Click);
            var btnAplicar = CrearBoton("Aplicar Cupón", new Point(360, 90), btnAplicar_Click);
            var btnEstado = CrearBoton("Activar/Desactivar", new Point(530, 90), btnEstado_Click);
            var btnActualizar = CrearBoton("Actualizar", new Point(700, 90), btnActualizar_Click);
            /// this.Controls.Add(btnCrear);
            /// this.Controls.Add(btnValidar);
            /// this.Controls.Add(btnAplicar);
            /// this.Controls.Add(btnEstado);
            /// this.Controls.Add(btnActualizar);

            _lblTotalCupones = CrearEstadistica("Total Cupones", "0", new Point(20, 150));
            _lblDescuentoTotal = CrearEstadistica("Descuento Otorgado", "$0.00", new Point(180, 150), Color.FromArgb(40, 167, 69));
            /// this.Controls.Add(_lblTotalCupones);
            /// this.Controls.Add(_lblDescuentoTotal);

            _gridCupones = new DataGridView
            {
                Location = new Point(20, 240),
                Size = new Size(this.Width - 40, this.Height - 280),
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
            /// _gridCupones.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 50);
            /// _gridCupones.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            /// _gridCupones.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            /// _gridCupones.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 36);
            /// _gridCupones.DefaultCellStyle.ForeColor = Color.White;
            /// _gridCupones.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            /// _gridCupones.DefaultCellStyle.SelectionForeColor = Color.White;
            /// _gridCupones.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            /// _gridCupones.RowTemplate.Height = 40;

            /// _gridCupones.Columns.Add("Code", "Código");
            /// _gridCupones.Columns.Add("Description", "Descripción");
            /// _gridCupones.Columns.Add("Type", "Tipo");
            /// _gridCupones.Columns.Add("Value", "Valor");
            /// _gridCupones.Columns.Add("UsageLimit", "Límite Uso");
            /// _gridCupones.Columns.Add("UsageCount", "Usado");
            /// _gridCupones.Columns.Add("IsActive", "Estado");

            /// this.Controls.Add(_gridCupones);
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
            var panel = new Panel { Location = location, Size = new Size(150, 70), BackColor = Color.FromArgb(32, 32, 36), Padding = new Padding(10) };
            var lblValor = new Label { Text = valor, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = color, AutoSize = true, Location = new Point(10, 10) };
            var lblTit = new Label { Text = titulo, Font = new Font("Segoe UI", 9), ForeColor = Color.Silver, AutoSize = true, Location = new Point(10, 40) };
            /// panel.Controls.Add(lblValor);
            /// panel.Controls.Add(lblTit);
            /// this.Controls.Add(panel);
            return lblValor;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            var form = new Form { Text = "Crear Cupón", Size = new Size(500, 420), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblCodigo = new Label { Text = "Código del Cupón:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtCodigo = new TextBox { Location = new Point(20, 40), Size = new Size(440, 25) };
            var lblDesc = new Label { Text = "Descripción:", Location = new Point(20, 75), AutoSize = true, ForeColor = Color.White };
            var txtDesc = new TextBox { Location = new Point(20, 95), Size = new Size(440, 25) };
            var lblTipo = new Label { Text = "Tipo de Descuento:", Location = new Point(20, 130), AutoSize = true, ForeColor = Color.White };
            var cbTipo = new ComboBox { Location = new Point(20, 150), Size = new Size(160, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            /// cbTipo.Items.AddRange(new object[] { "Percentage", "FixedAmount" });
            /// cbTipo.SelectedIndex = 0;
            var lblValor = new Label { Text = "Valor:", Location = new Point(200, 130), AutoSize = true, ForeColor = Color.White };
            var nudValor = new NumericUpDown { Location = new Point(200, 150), Size = new Size(120, 25), Maximum = 100000, DecimalPlaces = 2 };
            var lblMin = new Label { Text = "Compra Mínima ($):", Location = new Point(20, 185), AutoSize = true, ForeColor = Color.White };
            var nudMin = new NumericUpDown { Location = new Point(20, 205), Size = new Size(120, 25), Maximum = 100000, DecimalPlaces = 2 };
            var lblMax = new Label { Text = "Descuento Máximo ($):", Location = new Point(160, 185), AutoSize = true, ForeColor = Color.White };
            var nudMax = new NumericUpDown { Location = new Point(160, 205), Size = new Size(120, 25), Maximum = 100000, DecimalPlaces = 2 };
            var lblLimite = new Label { Text = "Límite de Usos:", Location = new Point(300, 185), AutoSize = true, ForeColor = Color.White };
            var nudLimite = new NumericUpDown { Location = new Point(300, 205), Size = new Size(80, 25), Maximum = 10000, Value = 1 };
            var lblVence = new Label { Text = "Fecha de Vencimiento (opcional):", Location = new Point(20, 240), AutoSize = true, ForeColor = Color.White };
            var dtpVence = new DateTimePicker { Location = new Point(20, 260), Size = new Size(200, 25), Format = DateTimePickerFormat.Short, Checked = true, ShowCheckBox = true };
            var btnGuardar = new Button { Text = "Crear Cupón", Location = new Point(20, 310), Size = new Size(130, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(170, 310), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                string codigo = txtCodigo.Text.Trim();
                if (string.IsNullOrEmpty(codigo)) { MessageBox.Show("Ingrese un código"); return; }
                string tipo = cbTipo.SelectedItem.ToString();
                decimal valor = nudValor.Value;
                decimal min = nudMin.Value;
                decimal max = nudMax.Value;
                int limite = (int)nudLimite.Value;
                /// DateTime? expiracion = dtpVence.Checked ? dtpVence.Value : (DateTime?)null;
                var cupon = _service.CreateCoupon(codigo, txtDesc.Text.Trim(), tipo, valor, min, max, limite, expiracion);
                CargarCupones();
                /// Logger.Info($"Coupon: cupón creado {cupon.Code} - {tipo} {valor}");
                /// MessageBox.Show($"Cupón creado: {cupon.Code}\nDescuento: {valor} {tipo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                /// form.Close();
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblCodigo); form.Controls.Add(txtCodigo);
            /// form.Controls.Add(lblDesc); form.Controls.Add(txtDesc);
            /// form.Controls.Add(lblTipo); form.Controls.Add(cbTipo);
            /// form.Controls.Add(lblValor); form.Controls.Add(nudValor);
            /// form.Controls.Add(lblMin); form.Controls.Add(nudMin);
            /// form.Controls.Add(lblMax); form.Controls.Add(nudMax);
            /// form.Controls.Add(lblLimite); form.Controls.Add(nudLimite);
            /// form.Controls.Add(lblVence); form.Controls.Add(dtpVence);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            var form = new Form { Text = "Validar Cupón", Size = new Size(450, 250), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblCodigo = new Label { Text = "Código del Cupón:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtCodigo = new TextBox { Location = new Point(20, 40), Size = new Size(390, 25) };
            var lblMonto = new Label { Text = "Monto de Compra ($):", Location = new Point(20, 80), AutoSize = true, ForeColor = Color.White };
            var nudMonto = new NumericUpDown { Location = new Point(20, 100), Size = new Size(120, 25), Maximum = 100000, DecimalPlaces = 2 };
            var lblResultado = new Label { Text = "", Location = new Point(20, 145), AutoSize = true, ForeColor = Color.White };
            var btnValidar = new Button { Text = "Validar", Location = new Point(20, 185), Size = new Size(120, 35), BackColor = Color.FromArgb(63, 81, 181), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 185), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnValidar.Click += (s, ev) =>
            {
                string codigo = txtCodigo.Text.Trim();
                decimal monto = nudMonto.Value;
                var resultado = _service.ValidateCoupon(codigo, monto);
                if (resultado.IsValid)
                {
                    /// lblResultado.ForeColor = Color.FromArgb(40, 167, 69);
                    /// lblResultado.Text = $"Válido. Descuento: ${resultado.DiscountAmount:F2} | Total a pagar: ${resultado.FinalAmount:F2}";
                }
                /// else
                {
                    /// lblResultado.ForeColor = Color.FromArgb(220, 53, 69);
                    /// lblResultado.Text = $"Inválido: {resultado.ErrorMessage}";
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblCodigo); form.Controls.Add(txtCodigo);
            /// form.Controls.Add(lblMonto); form.Controls.Add(nudMonto);
            /// form.Controls.Add(lblResultado);
            /// form.Controls.Add(btnValidar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            /// MessageBox.Show("Para aplicar un cupón, seleccione una venta en el módulo Vender y use la opción 'Aplicar Cupón'.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEstado_Click(object sender, EventArgs e)
        {
            if (_gridCupones.CurrentRow == null) { MessageBox.Show("Seleccione un cupón"); return; }
            string codigo = _gridCupones.CurrentRow.Cells["Code"].Value.ToString();
            bool activo = Convert.ToBoolean(_gridCupones.CurrentRow.Cells["IsActive"].Value);
            bool ok = _service.SetCouponStatus(codigo, !activo);
            if (ok)
            {
                CargarCupones();
                /// Logger.Info($"Coupon: cupón {codigo} {(activo ? "desactivado" : "activado")}");
                /// MessageBox.Show($"Cupón {(activo ? "desactivado" : "activado")} correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            /// else
            {
                /// MessageBox.Show("No se pudo cambiar el estado del cupón", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e) => CargarCupones();

        private void CargarCupones()
        {
            /// // Stats only (full listing needs GetAllCoupons exposed). Show stats in cards.
            var stats = _service.GetStats();
            /// _lblTotalCupones.Text = stats.TotalCoupons.ToString();
            /// _lblDescuentoTotal.Text = $"${stats.TotalDiscountGiven:F2}";
        }
    }
}
