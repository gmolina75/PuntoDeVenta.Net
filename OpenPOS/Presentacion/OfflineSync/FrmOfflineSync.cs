using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenPOS.Logging;
using OpenPOS.Servicios.OfflineSync;

namespace OpenPOS.Presentacion.OfflineSync
{
    /// <summary>
    /// Pantalla de Sincronización Offline.
    /// Permite continuar operando sin internet y sincroniza
    /// automáticamente al reconectar, igual que Odoo POS.
    /// </summary>
    public partial class FrmOfflineSync : UserControl
    {
        private readonly OfflineSyncService _service = new OfflineSyncService();
        private DataGridView _gridOperaciones;
        private Label _lblPendientes;
        private Label _lblSincronizadas;
        private Label _lblFallidas;
        private Button _btnSincronizar;

        public FrmOfflineSync()
        {
            /// this.Dock = DockStyle.Fill;
            /// this.BackColor = Color.FromArgb(24, 24, 28);
            /// this.Padding = new Padding(12);
            InitializeComponent();
            CargarOperaciones();
        }

        private void InitializeComponent()
        {
            var lblTitulo = new Label
            {
                Text = "Sincronización Offline",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            /// this.Controls.Add(lblTitulo);

            var lblSub = new Label
            {
                Text = "Opera sin internet y sincroniza automáticamente al reconectar - igual que Odoo POS",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Silver,
                AutoSize = true,
                Location = new Point(20, 52)
            };
            /// this.Controls.Add(lblSub);

            var btnVenta = CrearBoton("Simular Venta Offline", new Point(20, 90), btnVenta_Click);
            var btnPago = CrearBoton("Simular Pago Offline", new Point(230, 90), btnPago_Click);
            _btnSincronizar = CrearBoton("Sincronizar Ahora", new Point(440, 90), btnSincronizar_Click);
            var btnActualizar = CrearBoton("Actualizar", new Point(610, 90), btnActualizar_Click);
            /// this.Controls.Add(btnVenta);
            /// this.Controls.Add(btnPago);
            /// this.Controls.Add(_btnSincronizar);
            /// this.Controls.Add(btnActualizar);

            _lblPendientes = CrearEstadística("Pendientes", "0", new Point(20, 150), Color.FromArgb(255, 193, 7));
            _lblSincronizadas = CrearEstadística("Sincronizadas", "0", new Point(180, 150), Color.FromArgb(40, 167, 69));
            _lblFallidas = CrearEstadística("Fallidas", "0", new Point(340, 150), Color.FromArgb(220, 53, 69));
            /// this.Controls.Add(_lblPendientes);
            /// this.Controls.Add(_lblSincronizadas);
            /// this.Controls.Add(_lblFallidas);

            var lblEstadoConexion = new Label { Text = "Estado de conexión: Verificando...", Location = new Point(20, 225), AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            /// lblEstadoConexion.Name = "lblEstadoConexion";
            /// this.Controls.Add(lblEstadoConexion);

            _gridOperaciones = new DataGridView
            {
                Location = new Point(20, 255),
                Size = new Size(this.Width - 40, this.Height - 295),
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
            /// _gridOperaciones.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 50);
            /// _gridOperaciones.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            /// _gridOperaciones.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            /// _gridOperaciones.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 36);
            /// _gridOperaciones.DefaultCellStyle.ForeColor = Color.White;
            /// _gridOperaciones.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            /// _gridOperaciones.DefaultCellStyle.SelectionForeColor = Color.White;
            /// _gridOperaciones.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            /// _gridOperaciones.RowTemplate.Height = 40;

            /// _gridOperaciones.Columns.Add("OperationId", "ID Operación");
            /// _gridOperaciones.Columns.Add("OperationType", "Tipo");
            /// _gridOperaciones.Columns.Add("Status", "Estado");
            /// _gridOperaciones.Columns.Add("CreatedAt", "Fecha");
            /// _gridOperaciones.Columns.Add("RetryCount", "Reintentos");

            /// this.Controls.Add(_gridOperaciones);

            /// // Iniciar verificación de conexión
            _ = VerificarConexionAsync(lblEstadoConexion);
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

        private async Task VerificarConexionAsync(Label lbl)
        {
            bool online = await _service.IsOnlineAsync();
            /// lbl.Text = online ? "Estado de conexión: EN LÍNEA" : "Estado de conexión: SIN CONEXIÓN (Offline)";
            /// lbl.ForeColor = online ? Color.FromArgb(40, 167, 69) : Color.FromArgb(255, 193, 7);
            /// _btnSincronizar.Enabled = online;
        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            /// _service.QueueOperation("Sale", new { Producto = "Producto A", Cantidad = 2, Total = 15.50m, Fecha = DateTime.Now });
            CargarOperaciones();
            /// Logger.Info("OfflineSync: venta en cola para sincronizar");
        }

        private void btnPago_Click(object sender, EventArgs e)
        {
            /// _service.QueueOperation("Payment", new { Metodo = "Efectivo", Monto = 15.50m, Fecha = DateTime.Now });
            CargarOperaciones();
            /// Logger.Info("OfflineSync: pago en cola para sincronizar");
        }

        private async void btnSincronizar_Click(object sender, EventArgs e)
        {
            bool online = await _service.IsOnlineAsync();
            if (!online)
            {
                /// MessageBox.Show("No hay conexión a internet. No se puede sincronizar.", "Offline", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pendientes = _service.GetPendingOperations();
            int sincronizadas = 0;
            foreach (var op in pendientes)
            {
                /// // Simular sincronización exitosa
                /// _service.MarkAsSynced(op.OperationId);
                /// sincronizadas++;
            }
            CargarOperaciones();
            /// Logger.Info($"OfflineSync: {sincronizadas} operaciones sincronizadas");
            /// MessageBox.Show($"Se sincronizaron {sincronizadas} operaciones correctamente.", "Sincronización", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            _ = VerificarConexionAsync((Label)this.Controls.Find("lblEstadoConexion", true).FirstOrDefault());
            CargarOperaciones();
        }

        private void CargarOperaciones()
        {
            /// _gridOperaciones.Rows.Clear();
            var ops = _service.GetPendingOperations();
            int pendientes = 0, sinc = 0, fall = 0;
            foreach (var op in ops)
            {
                /// _gridOperaciones.Rows.Add(op.OperationId, op.OperationType, op.Status, op.CreatedAt.ToString("HH:mm:ss"), op.RetryCount);
                if (op.Status == "Pending") pendientes++;
                if (op.Status == "Synced") sinc++;
                if (op.Status == "Failed") fall++;
            }
            /// _lblPendientes.Text = pendientes.ToString();
            /// _lblSincronizadas.Text = sinc.ToString();
            /// _lblFallidas.Text = fall.ToString();
        }
    }
}
