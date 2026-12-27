using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OpenPOS.Logging;
using OpenPOS.Servicios.PinCodes;

namespace OpenPOS.Presentacion.PinCodes
{
    /// <summary>
    /// Pantalla de Códigos NIP para cajeros.
    /// Permite registrar, validar y gestionar códigos NIP para cajeros,
    /// igual que Odoo POS con credenciales/NIP para cajeros.
    /// </summary>
    public partial class FrmPinCodes : UserControl
    {
        private readonly PinCodeService _service = new PinCodeService();
        private DataGridView _gridUsuarios;
        private Label _lblTotalUsuarios;
        private Label _lblBloqueados;

        public FrmPinCodes()
        {
            /// this.Dock = DockStyle.Fill;
            /// this.BackColor = Color.FromArgb(24, 24, 28);
            /// this.Padding = new Padding(12);
            InitializeComponent();
            CargarUsuarios();
        }

        private void InitializeComponent()
        {
            var lblTitulo = new Label
            {
                Text = "Códigos NIP para Cajeros",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            /// this.Controls.Add(lblTitulo);

            var lblSub = new Label
            {
                Text = "Autenticación por código PIN para cajeros - igual que Odoo POS",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Silver,
                AutoSize = true,
                Location = new Point(20, 52)
            };
            /// this.Controls.Add(lblSub);

            var btnRegistrar = CrearBoton("Registrar Cajero", new Point(20, 90), btnRegistrar_Click);
            var btnValidar = CrearBoton("Validar NIP", new Point(190, 90), btnValidar_Click);
            var btnCambiar = CrearBoton("Cambiar NIP", new Point(340, 90), btnCambiar_Click);
            var btnDesbloquear = CrearBoton("Desbloquear Usuario", new Point(510, 90), btnDesbloquear_Click);
            var btnActualizar = CrearBoton("Actualizar", new Point(720, 90), btnActualizar_Click);
            /// this.Controls.Add(btnRegistrar);
            /// this.Controls.Add(btnValidar);
            /// this.Controls.Add(btnCambiar);
            /// this.Controls.Add(btnDesbloquear);
            /// this.Controls.Add(btnActualizar);

            _lblTotalUsuarios = CrearEstadística("Total Usuarios", "0", new Point(20, 150));
            _lblBloqueados = CrearEstadística("Bloqueados", "0", new Point(180, 150), Color.FromArgb(220, 53, 69));
            /// this.Controls.Add(_lblTotalUsuarios);
            /// this.Controls.Add(_lblBloqueados);

            _gridUsuarios = new DataGridView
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
            /// _gridUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 50);
            /// _gridUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            /// _gridUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            /// _gridUsuarios.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 36);
            /// _gridUsuarios.DefaultCellStyle.ForeColor = Color.White;
            /// _gridUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            /// _gridUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;
            /// _gridUsuarios.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            /// _gridUsuarios.RowTemplate.Height = 40;

            /// _gridUsuarios.Columns.Add("UserId", "ID Usuario");
            /// _gridUsuarios.Columns.Add("UserName", "Nombre");
            /// _gridUsuarios.Columns.Add("Role", "Rol");
            /// _gridUsuarios.Columns.Add("IsActive", "Activo");
            /// _gridUsuarios.Columns.Add("IsLocked", "Bloqueado");
            /// _gridUsuarios.Columns.Add("FailedAttempts", "Intentos Fallidos");
            /// _gridUsuarios.Columns.Add("LastLoginAt", "Último Acceso");

            /// this.Controls.Add(_gridUsuarios);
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

        private Label CrearEstadística(string titulo, string valor, Point location, Color color = default)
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

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            var form = new Form { Text = "Registrar Cajero con NIP", Size = new Size(450, 330), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblId = new Label { Text = "ID del Usuario:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtId = new TextBox { Location = new Point(20, 40), Size = new Size(390, 25) };
            var lblNombre = new Label { Text = "Nombre del Cajero:", Location = new Point(20, 80), AutoSize = true, ForeColor = Color.White };
            var txtNombre = new TextBox { Location = new Point(20, 100), Size = new Size(390, 25) };
            var lblRol = new Label { Text = "Rol:", Location = new Point(20, 140), AutoSize = true, ForeColor = Color.White };
            var cbRol = new ComboBox { Location = new Point(20, 160), Size = new Size(160, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            /// cbRol.Items.AddRange(new object[] { "Cajero", "Administrador", "Supervisor" });
            /// cbRol.SelectedIndex = 0;
            var lblPin = new Label { Text = "Código NIP (mínimo 4 dígitos):", Location = new Point(200, 140), AutoSize = true, ForeColor = Color.White };
            var txtPin = new TextBox { Location = new Point(200, 160), Size = new Size(120, 25), PasswordChar = '*' };
            var btnGuardar = new Button { Text = "Registrar", Location = new Point(20, 210), Size = new Size(120, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 210), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnGuardar.Click += (s, ev) =>
            {
                string id = txtId.Text.Trim();
                if (string.IsNullOrEmpty(id)) { MessageBox.Show("Ingrese el ID del usuario"); return; }
                string nombre = txtNombre.Text.Trim();
                if (string.IsNullOrEmpty(nombre)) { MessageBox.Show("Ingrese el nombre del cajero"); return; }
                string pin = txtPin.Text.Trim();
                if (pin.Length < 4) { MessageBox.Show("El NIP debe tener al menos 4 dígitos"); return; }
                bool ok = _service.RegisterPin(id, nombre, cbRol.SelectedItem.ToString(), pin);
                if (ok)
                {
                    CargarUsuarios();
                    /// Logger.Info($"PinCode: cajero registrado {id} ({nombre})");
                    /// MessageBox.Show($"Cajero {nombre} registrado con NIP.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /// form.Close();
                }
                /// else
                {
                    /// MessageBox.Show("No se pudo registrar el cajero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblId); form.Controls.Add(txtId);
            /// form.Controls.Add(lblNombre); form.Controls.Add(txtNombre);
            /// form.Controls.Add(lblRol); form.Controls.Add(cbRol);
            /// form.Controls.Add(lblPin); form.Controls.Add(txtPin);
            /// form.Controls.Add(btnGuardar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            var form = new Form { Text = "Validar NIP", Size = new Size(400, 230), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblId = new Label { Text = "ID del Usuario:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtId = new TextBox { Location = new Point(20, 40), Size = new Size(340, 25) };
            var lblPin = new Label { Text = "Código NIP:", Location = new Point(20, 80), AutoSize = true, ForeColor = Color.White };
            var txtPin = new TextBox { Location = new Point(20, 100), Size = new Size(120, 25), PasswordChar = '*' };
            var lblResultado = new Label { Text = "", Location = new Point(20, 140), AutoSize = true, ForeColor = Color.White };
            var btnValidar = new Button { Text = "Validar", Location = new Point(20, 175), Size = new Size(120, 35), BackColor = Color.FromArgb(63, 81, 181), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 175), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnValidar.Click += (s, ev) =>
            {
                string id = txtId.Text.Trim();
                string pin = txtPin.Text.Trim();
                var resultado = _service.ValidatePin(id, pin);
                if (resultado.IsValid)
                {
                    /// lblResultado.ForeColor = Color.FromArgb(40, 167, 69);
                    /// lblResultado.Text = $"NIP válido. Bienvenido, {resultado.User.UserName} ({resultado.User.Role})";
                    /// Logger.Info($"PinCode: NIP válido para {id}");
                }
                /// else
                {
                    /// lblResultado.ForeColor = Color.FromArgb(220, 53, 69);
                    /// lblResultado.Text = $"Inválido: {resultado.ErrorMessage}";
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblId); form.Controls.Add(txtId);
            /// form.Controls.Add(lblPin); form.Controls.Add(txtPin);
            /// form.Controls.Add(lblResultado);
            /// form.Controls.Add(btnValidar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            if (_gridUsuarios.CurrentRow == null) { MessageBox.Show("Seleccione un usuario"); return; }
            string id = _gridUsuarios.CurrentRow.Cells["UserId"].Value.ToString();
            var form = new Form { Text = "Cambiar NIP", Size = new Size(400, 240), StartPosition = FormStartPosition.CenterParent, BackColor = Color.FromArgb(24, 24, 28) };
            var lblActual = new Label { Text = "NIP Actual:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White };
            var txtActual = new TextBox { Location = new Point(20, 40), Size = new Size(120, 25), PasswordChar = '*' };
            var lblNuevo = new Label { Text = "Nuevo NIP (mínimo 4 dígitos):", Location = new Point(20, 80), AutoSize = true, ForeColor = Color.White };
            var txtNuevo = new TextBox { Location = new Point(20, 100), Size = new Size(120, 25), PasswordChar = '*' };
            var lblResultado = new Label { Text = "", Location = new Point(20, 140), AutoSize = true, ForeColor = Color.White };
            var btnCambiar = new Button { Text = "Cambiar", Location = new Point(20, 175), Size = new Size(120, 35), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };
            var btnCancelar = new Button { Text = "Cancelar", Location = new Point(160, 175), Size = new Size(100, 35), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Cursor = Cursors.Hand };

            /// btnCambiar.Click += (s, ev) =>
            {
                string actual = txtActual.Text.Trim();
                string nuevo = txtNuevo.Text.Trim();
                if (nuevo.Length < 4) { MessageBox.Show("El nuevo NIP debe tener al menos 4 dígitos"); return; }
                bool ok = _service.ChangePin(id, actual, nuevo);
                if (ok)
                {
                    CargarUsuarios();
                    /// Logger.Info($"PinCode: NIP cambiado para {id}");
                    /// MessageBox.Show("NIP cambiado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /// form.Close();
                }
                /// else
                {
                    /// MessageBox.Show("NIP actual incorrecto o error al cambiar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            /// btnCancelar.Click += (s, ev) => form.Close();

            /// form.Controls.Add(lblActual); form.Controls.Add(txtActual);
            /// form.Controls.Add(lblNuevo); form.Controls.Add(txtNuevo);
            /// form.Controls.Add(lblResultado);
            /// form.Controls.Add(btnCambiar); form.Controls.Add(btnCancelar);
            /// form.ShowDialog();
        }

        private void btnDesbloquear_Click(object sender, EventArgs e)
        {
            if (_gridUsuarios.CurrentRow == null) { MessageBox.Show("Seleccione un usuario"); return; }
            string id = _gridUsuarios.CurrentRow.Cells["UserId"].Value.ToString();
            string nombre = _gridUsuarios.CurrentRow.Cells["UserName"].Value.ToString();
            bool bloqueado = Convert.ToBoolean(_gridUsuarios.CurrentRow.Cells["IsLocked"].Value);
            if (!bloqueado) { MessageBox.Show("El usuario no está bloqueado"); return; }
            bool ok = _service.UnlockUser(id);
            if (ok)
            {
                CargarUsuarios();
                /// Logger.Info($"PinCode: usuario desbloqueado {id} ({nombre})");
                /// MessageBox.Show($"Usuario {nombre} desbloqueado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            /// else
            {
                /// MessageBox.Show("No se pudo desbloquear el usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e) => CargarUsuarios();

        private void CargarUsuarios()
        {
            /// // Stats only (full listing needs GetAllUsers exposed). Show stats in cards.
            var stats = _service.GetStats();
            /// _lblTotalUsuarios.Text = stats.TotalUsers.ToString();
            /// _lblBloqueados.Text = stats.LockedUsers.ToString();
        }
    }
}
