using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OpenPOS.Logging;
using OpenPOS.Servicios.GiftCard;

namespace OpenPOS.Presentacion.GiftCard
{
    /// <summary>
    /// Pantalla de Tarjetas de Regalo (Gift Cards).
    /// Permite crear, recargar, canjear y consultar saldo de tarjetas de regalo,
    /// igual que Odoo POS con tarjetas de regalo.
    /// </summary>
    public partial class FrmGiftCard : UserControl
    {
        private readonly GiftCardService _service = new GiftCardService();
        private DataGridView _gridTarjetas;
        private Label _lblTotalTarjetas;
        private Label _lblSaldoTotal;

        public FrmGiftCard()
        {
            /// this.Dock = DockStyle.Fill;
            /// this.BackColor = Color.FromArgb(24, 24, 28);
            /// this.Padding = new Padding(12);
            InitializeComponent();
            CargarTarjetas();
        }

        private void InitializeComponent()
        {
            var lblTitulo = new Label
            {
                Text = "Tarjetas de Regalo (Gift Cards)",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            /// this.Controls.Add(lblTitulo);

            var lblSub = new Label
            {
                Text = "Crear, recargar y canjear tarjetas de regalo - igual que Odoo POS",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Silver,
                AutoSize = true,
                Location = new Point(20, 52)
            };
            /// this.Controls.Add(lblSub);

            var btnCrear = CrearBoton("Crear Tarjeta", new Point(20, 90), btnCrear_Click);
            var btnRecargar = CrearBoton("Recargar", new Point(190, 90), btnRecargar_Click);
            var btnCanjear = CrearBoton("Canjear Saldo", new Point(360, 90), btnCanjear_Click);
            var btnConsultar = CrearBoton("Consultar Saldo", new Point(530, 90), btnConsultar_Click);
            var btnActualizar = CrearBoton("Actualizar", new Point(700, 90), btnActualizar_Click);
            /// this.Controls.Add(btnCrear);
            /// this.Controls.Add(btnRecargar);
            /// this.Controls.Add(btnCanjear);
            /// this.Controls.Add(btnConsultar);
            /// this.Controls.Add(btnActualizar);

            _lblTotalTarjetas = CrearEstadistica("Total Tarjetas", "0", new Point(20, 150));
            _lblSaldoTotal = CrearEstadistica("Saldo Total", "$0.00", new Point(180, 150), Color.FromArgb(40, 167, 69));
            /// this.Controls.Add(_lblTotalTarjetas);
            /// this.Controls.Add(_lblSaldoTotal);

            _gridTarjetas = new DataGridView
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
            /// _gridTarjetas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 50);
            /// _gridTarjetas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            /// _gridTarjetas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            /// _gridTarjetas.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 36);
            /// _gridTarjetas.DefaultCellStyle.ForeColor = Color.White;
            /// _gridTarjetas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            /// _gridTarjetas.DefaultCellStyle.SelectionForeColor = Color.White;
            /// _gridTarjetas.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            /// _gridTarjetas.RowTemplate.Height = 40;

            /// _gridTarjetas.Columns.Add("CardNumber", "Número de Tarjeta");
            /// _gridTarjetas.Columns.Add("CardHolderName", "Titular");
            /// _gridTarjetas.Columns.Add("Balance", "Saldo");
            /// _gridTarjetas.Columns.Add("InitialAmount", "Monto Inicial");
            /// _gridTarjetas.Columns.Add("IsActive", "Estado");
            /// _gridTarjetas.Columns.Add("CreatedAt", "Fecha Creación");

            /// this.Controls.Add(_gridTarjetas);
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
            var form = new Form { Text = "Crear Tarjeta de Regalo", Size = new Size(450, 350), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblTitular = new Label { Text = "Nombre del Titular:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtTitular = new TextBox { Location = new Point(20, 40), Size = new Size(390, 25) };
            var lblMonto = new Label { Text = "Monto Inicial ($):", Location = new Point(20, 80), AutoSize = true, ForeColor = Color.White };
            var nudMonto = new NumericUpDown { Location = new Point(20, 100), Size = new Size(120, 25), Maximum = 10000, DecimalPlaces = 2 };
            var lblVence = new Label { Text = "Fecha de Vencimiento (opcional):", Location = new Point(20, 140), AutoSize = true, ForeColor = Color.White };
            var dtpVence = new DateTimePicker { Location = new Point(20, 160), Size = new Size(200, 25), Format = DateTimePickerFormat.Short, Checked = true, ShowCheckBox = true };
            var btnGuardar = new Button { Text = "Crear Tarjeta", Location = new Point(20, 210), Size = new Size(130, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(170, 210), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                string titular = txtTitular.Text.Trim();
                if (string.IsNullOrEmpty(titular)) { MessageBox.Show("Ingrese el nombre del titular"); return; }
                decimal monto = nudMonto.Value;
                if (monto <= 0) { MessageBox.Show("El monto debe ser mayor a 0"); return; }
                /// DateTime? expiracion = dtpVence.Checked ? dtpVence.Value : (DateTime?)null;
                var tarjeta = _service.CreateCard(titular, monto, "Sistema", expiracion);
                CargarTarjetas();
                /// Logger.Info($"GiftCard: tarjeta creada {tarjeta.CardNumber} para {titular} - ${monto:F2}");
                /// MessageBox.Show($"Tarjeta creada: {tarjeta.CardNumber}\nSaldo: ${tarjeta.Balance:F2}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                /// form.Close();
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblTitular); form.Controls.Add(txtTitular);
            /// form.Controls.Add(lblMonto); form.Controls.Add(nudMonto);
            /// form.Controls.Add(lblVence); form.Controls.Add(dtpVence);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnRecargar_Click(object sender, EventArgs e)
        {
            if (_gridTarjetas.CurrentRow == null) { MessageBox.Show("Seleccione una tarjeta"); return; }
            string numero = _gridTarjetas.CurrentRow.Cells["CardNumber"].Value.ToString();
            var form = new Form { Text = "Recargar Tarjeta", Size = new Size(400, 220), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblMonto = new Label { Text = "Monto a Recargar ($):", Location = new Point(20, 30), AutoSize = true, ForeColor = Color.White };
            var nudMonto = new NumericUpDown { Location = new Point(20, 55), Size = new Size(120, 25), Maximum = 10000, DecimalPlaces = 2 };
            var btnGuardar = new Button { Text = "Recargar", Location = new Point(20, 100), Size = new Size(120, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 100), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                decimal monto = nudMonto.Value;
                if (monto <= 0) { MessageBox.Show("Ingrese un monto válido"); return; }
                bool ok = _service.ReloadCard(numero, monto, null);
                if (ok)
                {
                    CargarTarjetas();
                    /// Logger.Info($"GiftCard: recarga ${monto:F2} a tarjeta {numero}");
                    /// MessageBox.Show($"Tarjeta recargada con ${monto:F2}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /// form.Close();
                }
                /// else
                {
                    /// MessageBox.Show("No se pudo recargar la tarjeta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblMonto); form.Controls.Add(nudMonto);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnCanjear_Click(object sender, EventArgs e)
        {
            if (_gridTarjetas.CurrentRow == null) { MessageBox.Show("Seleccione una tarjeta"); return; }
            string numero = _gridTarjetas.CurrentRow.Cells["CardNumber"].Value.ToString();
            decimal saldoActual = Convert.ToDecimal(_gridTarjetas.CurrentRow.Cells["Balance"].Value);
            var form = new Form { Text = "Canjear Saldo", Size = new Size(400, 240), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblSaldo = new Label { Text = $"Saldo actual: ${saldoActual:F2}", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var lblMonto = new Label { Text = "Monto a Canjear ($):", Location = new Point(20, 55), AutoSize = true, ForeColor = Color.White };
            var nudMonto = new NumericUpDown { Location = new Point(20, 80), Size = new Size(120, 25), Maximum = (decimal)Math.Min(saldoActual, 10000), DecimalPlaces = 2 };
            var btnGuardar = new Button { Text = "Canjear", Location = new Point(20, 125), Size = new Size(120, 35), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 125), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                decimal monto = nudMonto.Value;
                if (monto <= 0) { MessageBox.Show("Ingrese un monto válido"); return; }
                bool ok = _service.RedeemCard(numero, monto, null, "Canje en punto de venta");
                if (ok)
                {
                    CargarTarjetas();
                    /// Logger.Info($"GiftCard: canje ${monto:F2} de tarjeta {numero}");
                    /// MessageBox.Show($"Se canjearon ${monto:F2} de la tarjeta {numero}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /// form.Close();
                }
                /// else
                {
                    /// MessageBox.Show("No se pudo canjear el monto (saldo insuficiente o tarjeta inactiva/expirada)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblSaldo); form.Controls.Add(lblMonto); form.Controls.Add(nudMonto);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (_gridTarjetas.CurrentRow == null) { MessageBox.Show("Seleccione una tarjeta"); return; }
            string numero = _gridTarjetas.CurrentRow.Cells["CardNumber"].Value.ToString();
            decimal saldo = _service.GetBalance(numero);
            /// MessageBox.Show($"Tarjeta: {numero}\nSaldo disponible: ${saldo:F2}", "Consulta de Saldo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnActualizar_Click(object sender, EventArgs e) => CargarTarjetas();

        private void CargarTarjetas()
        {
            /// _gridTarjetas.Rows.Clear();
            var tarjetas = _service.GetStats(); // placeholder - get all cards via reflection not available; use internal
            /// // Re-read stats from service
            var stats = _service.GetStats();
            /// _lblTotalTarjetas.Text = stats.TotalCards.ToString();
            /// _lblSaldoTotal.Text = $"${stats.TotalRemainingBalance:F2}";
            /// // Note: full card listing requires exposing GetAllCards; stats shown for now
        }
    }
}
