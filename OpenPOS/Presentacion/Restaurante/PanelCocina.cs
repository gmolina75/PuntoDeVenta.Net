using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Restaurante
{
    public partial class PanelCocina : UserControl
    {
        // Colores por estado de comanda
        private readonly Color COLOR_PENDIENTE = Color.FromArgb(244, 67, 54);   // Rojo
        private readonly Color COLOR_PREPARACION = Color.FromArgb(255, 152, 0); // Naranja
        private readonly Color COLOR_LISTO = Color.FromArgb(76, 175, 80);       // Verde
        private readonly Color COLOR_ENTREGADO = Color.FromArgb(158, 158, 158); // Gris

        // Panel de comandas activas
        private readonly FlowLayoutPanel panelComandas;
        private readonly Dictionary<string, PanelComanda> comandasActivas = new Dictionary<string, PanelComanda>();

        public PanelCocina()
        {
            InitializeComponent();
            ConfigurarInterfaz();
            CargarComandasEjemplo();
            IniciarActualizacionTiempoReal();
        }

        private void ConfigurarInterfaz()
        {
            this.AutoScroll = true;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Name = "PanelCocina";
            this.Size = new Size(900, 600);

            var lblTitulo = new Label
            {
                Text = "🍳 VISOR DE COCINA - Comandas en Tiempo Real",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            this.Controls.Add(lblTitulo);

            panelComandas = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(20)
            };
            this.Controls.Add(panelComandas);

            // Filtros por estación
            var panelFiltros = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var lblFiltro = new Label
            {
                Text = "Estación:",
                Location = new Point(10, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
            panelFiltros.Controls.Add(lblFiltro);

            var btnTodas = new Button
            {
                Text = "Todas",
                Location = new Point(70, 15),
                Size = new Size(70, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTodas.Click += (s, e) => FiltrarComandas(null);
            panelFiltros.Controls.Add(btnTodas);

            var btnParrilla = new Button
            {
                Text = "Parrilla",
                Location = new Point(150, 15),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(211, 47, 47),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnParrilla.Click += (s, e) => FiltrarComandas("Parrilla");
            panelFiltros.Controls.Add(btnParrilla);

            var btnBarra = new Button
            {
                Text = "Barra",
                Location = new Point(240, 15),
                Size = new Size(70, 30),
                BackColor = Color.FromArgb(3, 169, 244),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBarra.Click += (s, e) => FiltrarComandas("Barra");
            panelFiltros.Controls.Add(btnBarra);

            var btnCocina = new Button
            {
                Text = "Cocina Caliente",
                Location = new Point(320, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(233, 30, 99),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCocina.Click += (s, e) => FiltrarComandas("Cocina Caliente");
            panelFiltros.Controls.Add(btnCocina);

            var btnPostres = new Button
            {
                Text = "Postres",
                Location = new Point(430, 15),
                Size = new Size(75, 30),
                BackColor = Color.FromArgb(156, 39, 176),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPostres.Click += (s, e) => FiltrarComandas("Postres");
            panelFiltros.Controls.Add(btnPostres);

            // Mover panelComandas abajo de filtros
            panelComandas.Top = panelFiltros.Bottom;
            panelComandas.Height = this.Height - panelFiltros.Height - lblTitulo.Height;
            this.Controls.Add(panelFiltros);
            this.Controls.SetChildIndex(panelFiltros, 1);
        }

        private void CargarComandasEjemplo()
        {
            // Comandos de ejemplo para mostrar funcionalidad
            AgregarComanda("COM-001", "Mesa 5", "Parrilla", "2 Filetes de res, 1 papas fritas", DateTime.Now.AddMinutes(-10), "Pendiente");
            AgregarComanda("COM-002", "Mesa 3", "Barra", "2 Margaritas, 1 Cerveza", DateTime.Now.AddMinutes(-5), "Pendiente");
            AgregarComanda("COM-003", "Mesa 8", "Cocina Caliente", "1 Pasta carbonara, 1 Ensalada", DateTime.Now.AddMinutes(-15), "Preparación");
            AgregarComanda("COM-004", "Mesa 2", "Postres", "1 Flan, 1 Helado", DateTime.Now.AddMinutes(-20), "Listo");
        }

        public void AgregarComanda(string numero, string mesa, string estacion, string items, DateTime hora, string estado)
        {
            if (comandasActivas.ContainsKey(numero)) return;

            var panel = new PanelComanda(numero, mesa, estacion, items, hora, estado);
            panel.ComandaActualizada += (s, e) => ActualizarEstadoComanda(numero, e.NuevoEstado);
            comandasActivas[numero] = panel;
            panelComandas.Controls.Add(panel);
        }

        private void ActualizarEstadoComanda(string numero, string nuevoEstado)
        {
            if (comandasActivas.TryGetValue(numero, out var panel))
            {
                panel.Estado = nuevoEstado;
                panelComandas.Controls.SetChildIndex(panel, 0);
                Logger.Info($"Cocina: Comanda {numero} actualizada a {nuevoEstado}");
            }
        }

        private void FiltrarComandas(string estacion)
        {
            foreach (var kvp in comandasActivas)
            {
                bool mostrar = estacion == null || kvp.Value.Estacion == estacion;
                kvp.Value.Visible = mostrar;
            }
        }

        private void IniciarActualizacionTiempoReal()
        {
            var timer = new Timer { Interval = 5000 };
            timer.Tick += (s, e) =>
            {
                // Simular llegada de nuevas comandas (en producción vendría de BD o API)
            };
            timer.Start();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.Name = "PanelCocina";
            this.Text = "Visor de Cocina";
            this.Size = new System.Drawing.Size(900, 600);
            this.ResumeLayout(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Panel individual de comanda de cocina
    /// </summary>
    public class PanelComanda : Panel
    {
        public string Numero { get; set; }
        public string Mesa { get; set; }
        public string Estacion { get; set; }
        public string Items { get; set; }
        public DateTime Hora { get; set; }
        public string Estado { get; set; }

        public event EventHandler<ComandaEstadoEventArgs> ComandaActualizada;

        private readonly Label lblNumero;
        private readonly Label lblMesa;
        private readonly Label lblEstacion;
        private readonly Label lblItems;
        private readonly Label lblHora;
        private readonly Label lblEstado;
        private readonly Button btnSiguienteEstado;

        public PanelComanda(string numero, string mesa, string estacion, string items, DateTime hora, string estado)
        {
            Numero = numero;
            Mesa = mesa;
            Estacion = estacion;
            Items = items;
            Hora = hora;
            Estado = estado;

            this.Size = new Size(350, 120);
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
            this.Margin = new Padding(10);
            this.Padding = new Padding(15);

            lblNumero = new Label
            {
                Text = $"#{numero}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(15, 10),
                AutoSize = true
            };
            this.Controls.Add(lblNumero);

            lblMesa = new Label
            {
                Text = $"Mesa: {mesa}",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(66, 66, 66),
                Location = new Point(150, 10),
                AutoSize = true
            };
            this.Controls.Add(lblMesa);

            lblHora = new Label
            {
                Text = $"Hora: {hora:HH:mm:ss}",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(117, 117, 117),
                Location = new Point(250, 10),
                AutoSize = true
            };
            this.Controls.Add(lblHora);

            lblEstacion = new Label
            {
                Text = $"Estación: {estacion}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                Location = new Point(15, 35),
                AutoSize = true
            };
            this.Controls.Add(lblEstacion);

            lblItems = new Label
            {
                Text = items,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(15, 55),
                Size = new Size(320, 40)
            };
            this.Controls.Add(lblItems);

            lblEstado = new Label
            {
                Text = $"Estado: {estado}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = ObtenerColorEstado(estado),
                Location = new Point(15, 90),
                AutoSize = true
            };
            this.Controls.Add(lblEstado);

            btnSiguienteEstado = new Button
            {
                Text = "Siguiente Estado",
                Size = new Size(110, 30),
                Location = new Point(220, 80),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSiguienteEstado.Click += BtnSiguienteEstado_Click;
            this.Controls.Add(btnSiguienteEstado);
        }

        private void BtnSiguienteEstado_Click(object sender, EventArgs e)
        {
            string nuevoEstado = Estado switch
            {
                "Pendiente" => "Preparación",
                "Preparación" => "Listo",
                "Listo" => "Entregado",
                _ => "Pendiente"
            };

            Estado = nuevoEstado;
            lblEstado.Text = $"Estado: {nuevoEstado}";
            lblEstado.ForeColor = ObtenerColorEstado(nuevoEstado);

            ComandaActualizada?.Invoke(this, new ComandaEstadoEventArgs(Numero, nuevoEstado));
        }

        private Color ObtenerColorEstado(string estado)
        {
            return estado switch
            {
                "Pendiente" => Color.FromArgb(244, 67, 54),
                "Preparación" => Color.FromArgb(255, 152, 0),
                "Listo" => Color.FromArgb(76, 175, 80),
                "Entregado" => Color.FromArgb(158, 158, 158),
                _ => Color.FromArgb(33, 33, 33)
            };
        }
    }

    public class ComandaEstadoEventArgs : EventArgs
    {
        public string NumeroComanda { get; }
        public string NuevoEstado { get; }

        public ComandaEstadoEventArgs(string numero, string nuevoEstado)
        {
            NumeroComanda = numero;
            NuevoEstado = nuevoEstado;
        }
    }
}
