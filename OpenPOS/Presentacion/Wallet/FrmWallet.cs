using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OpenPOS.Logging;
using OpenPOS.Servicios.Wallet;

namespace OpenPOS.Presentacion.Wallet
{
    /// <summary>
    /// Pantalla de Monedero Electrónico (E-Wallet).
    /// Permite depositar, pagar y reembolsar usando el monedero digital del cliente,
    /// igual que Odoo POS con monederos electrónicos.
    /// </summary>
    public partial class FrmWallet : UserControl
    {
        private readonly WalletService _service = new WalletService();
        private DataGridView _gridBilleteras;
        private Label _lblTotalBilleteras;
        private Label _lblSaldoTotal;

        public FrmWallet()
        {
            /// this.Dock = DockStyle.Fill;
            /// this.BackColor = Color.FromArgb(24, 24, 28);
            /// this.Padding = new Padding(12);
            InitializeComponent();
            CargarBilleteras();
        }

        private void InitializeComponent()
        {
            var lblTitulo = new Label
            {
                Text = "Monedero Electrónico (E-Wallet)",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            /// this.Controls.Add(lblTitulo);

            var lblSub = new Label
            {
                Text = "Deposite, pague y reembolse con la billetera digital del cliente - igual que Odoo POS",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Silver,
                AutoSize = true,
                Location = new Point(20, 52)
            };
            /// this.Controls.Add(lblSub);

            var btnDepositar = CrearBoton("Depositar", new Point(20, 90), btnDepositar_Click);
            var btnPagar = CrearBoton("Pagar con Billetera", new Point(190, 90), btnPagar_Click);
            var btnReembolsar = CrearBoton("Reembolsar", new Point(380, 90), btnReembolsar_Click);
            var btnConsultar = CrearBoton("Consultar Saldo", new Point(570, 90), btnConsultar_Click);
            var btnActualizar = CrearBoton("Actualizar", new Point(760, 90), btnActualizar_Click);
            /// this.Controls.Add(btnDepositar);
            /// this.Controls.Add(btnPagar);
            /// this.Controls.Add(btnReembolsar);
            /// this.Controls.Add(btnConsultar);
            /// this.Controls.Add(btnActualizar);

            _lblTotalBilleteras = CrearEstadistica("Total Billeteras", "0", new Point(20, 150));
            _lblSaldoTotal = CrearEstadistica("Saldo Total", "$0.00", new Point(180, 150), Color.FromArgb(40, 167, 69));
            /// this.Controls.Add(_lblTotalBilleteras);
            /// this.Controls.Add(_lblSaldoTotal);

            _gridBilleteras = new DataGridView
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
            /// _gridBilleteras.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 50);
            /// _gridBilleteras.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            /// _gridBilleteras.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            /// _gridBilleteras.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 36);
            /// _gridBilleteras.DefaultCellStyle.ForeColor = Color.White;
            /// _gridBilleteras.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            /// _gridBilleteras.DefaultCellStyle.SelectionForeColor = Color.White;
            /// _gridBilleteras.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            /// _gridBilleteras.RowTemplate.Height = 40;

            /// _gridBilleteras.Columns.Add("CustomerId", "ID Cliente");
            /// _gridBilleteras.Columns.Add("CustomerName", "Nombre");
            /// _gridBilleteras.Columns.Add("CustomerPhone", "Teléfono");
            /// _gridBilleteras.Columns.Add("Balance", "Saldo");
            /// _gridBilleteras.Columns.Add("IsActive", "Estado");
            /// _gridBilleteras.Columns.Add("LastActivityDate", "Última Actividad");

            /// this.Controls.Add(_gridBilleteras);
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

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            var form = new Form { Text = "Depositar a Monedero", Size = new Size(450, 300), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblId = new Label { Text = "ID del Cliente:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtId = new TextBox { Location = new Point(20, 40), Size = new Size(390, 25) };
            var lblNombre = new Label { Text = "Nombre del Cliente:", Location = new Point(20, 80), AutoSize = true, ForeColor = Color.White };
            var txtNombre = new TextBox { Location = new Point(20, 100), Size = new Size(390, 25) };
            var lblMonto = new Label { Text = "Monto a Depositar ($):", Location = new Point(20, 140), AutoSize = true, ForeColor = Color.White };
            var nudMonto = new NumericUpDown { Location = new Point(20, 160), Size = new Size(120, 25), Maximum = 100000, DecimalPlaces = 2 };
            var btnGuardar = new Button { Text = "Depositar", Location = new Point(20, 210), Size = new Size(120, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 210), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                string id = txtId.Text.Trim();
                if (string.IsNullOrEmpty(id)) { MessageBox.Show("Ingrese el ID del cliente"); return; }
                decimal monto = nudMonto.Value;
                if (monto <= 0) { MessageBox.Show("Ingrese un monto válido"); return; }
                string nombre = txtNombre.Text.Trim();
                bool ok = _service.Deposit(id, monto, null, $"Depósito en punto de venta - {nombre}");
                if (ok)
                {
                    CargarBilleteras();
                    /// Logger.Info($"Wallet: depósito ${monto:F2} a cliente {id}");
                    /// MessageBox.Show($"Se depositaron ${monto:F2} al monedero de {nombre}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /// form.Close();
                }
                /// else
                {
                    /// MessageBox.Show("No se pudo realizar el depósito", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblId); form.Controls.Add(txtId);
            /// form.Controls.Add(lblNombre); form.Controls.Add(txtNombre);
            /// form.Controls.Add(lblMonto); form.Controls.Add(nudMonto);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            if (_gridBilleteras.CurrentRow == null) { MessageBox.Show("Seleccione una billetera"); return; }
            string id = _gridBilleteras.CurrentRow.Cells["CustomerId"].Value.ToString();
            decimal saldo = Convert.ToDecimal(_gridBilleteras.CurrentRow.Cells["Balance"].Value);
            var form = new Form { Text = "Pagar con Monedero", Size = new Size(400, 260), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblSaldo = new Label { Text = $"Saldo disponible: ${saldo:F2}", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var lblMonto = new Label { Text = "Monto a Pagar ($):", Location = new Point(20, 55), AutoSize = true, ForeColor = Color.White };
            var nudMonto = new NumericUpDown { Location = new Point(20, 80), Size = new Size(120, 25), Maximum = (decimal)Math.Min(saldo, 100000), DecimalPlaces = 2 };
            var btnGuardar = new Button { Text = "Pagar", Location = new Point(20, 130), Size = new Size(120, 35), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 130), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                decimal monto = nudMonto.Value;
                if (monto <= 0) { MessageBox.Show("Ingrese un monto válido"); return; }
                bool ok = _service.Pay(id, monto, null, "Pago con monedero en punto de venta");
                if (ok)
                {
                    CargarBilleteras();
                    /// Logger.Info($"Wallet: pago ${monto:F2} con monedero de {id}");
                    /// MessageBox.Show($"Se pagaron ${monto:F2} con el monedero del cliente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /// form.Close();
                }
                /// else
                {
                    /// MessageBox.Show("Saldo insuficiente o cliente inactivo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblSaldo); form.Controls.Add(lblMonto); form.Controls.Add(nudMonto);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnReembolsar_Click(object sender, EventArgs e)
        {
            if (_gridBilleteras.CurrentRow == null) { MessageBox.Show("Seleccione una billetera"); return; }
            string id = _gridBilleteras.CurrentRow.Cells["CustomerId"].Value.ToString();
            var form = new Form { Text = "Reembolsar a Monedero", Size = new Size(400, 220), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblMonto = new Label { Text = "Monto a Reembolsar ($):", Location = new Point(20, 30), AutoSize = true, ForeColor = Color.White };
            var nudMonto = new NumericUpDown { Location = new Point(20, 55), Size = new Size(120, 25), Maximum = 100000, DecimalPlaces = 2 };
            var btnGuardar = new Button { Text = "Reembolsar", Location = new Point(20, 100), Size = new Size(120, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 100), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                decimal monto = nudMonto.Value;
                if (monto <= 0) { MessageBox.Show("Ingrese un monto válido"); return; }
                bool ok = _service.Refund(id, monto, null, "Reembolso a monedero");
                if (ok)
                {
                    CargarBilleteras();
                    /// Logger.Info($"Wallet: reembolso ${monto:F2} a cliente {id}");
                    /// MessageBox.Show($"Se reembolsaron ${monto:F2} al monedero del cliente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /// form.Close();
                }
                /// else
                {
                    /// MessageBox.Show("No se pudo realizar el reembolso", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblMonto); form.Controls.Add(nudMonto);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (_gridBilleteras.CurrentRow == null) { MessageBox.Show("Seleccione una billetera"); return; }
            string id = _gridBilleteras.CurrentRow.Cells["CustomerId"].Value.ToString();
            decimal saldo = _service.GetBalance(id);
            /// MessageBox.Show($"Cliente: {id}\nSaldo disponible: ${saldo:F2}", "Consulta de Saldo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnActualizar_Click(object sender, EventArgs e) => CargarBilleteras();

        private void CargarBilleteras()
        {
            /// // Stats only (full listing needs GetAllWallets exposed). Show stats in cards.
            var stats = _service.GetStats();
            /// _lblTotalBilleteras.Text = stats.TotalWallets.ToString();
            /// _lblSaldoTotal.Text = $"${stats.TotalBalance:F2}";
        }
    }
}
