using OpenPOS.Datos;
using OpenPOS.UI;
using OpenPOS.Logging;
using OpenPOS.Presentacion.CAJA;
using OpenPOS.Presentacion.Configuraciones;
using OpenPOS.Presentacion.Dashboard;
using OpenPOS.Presentacion.Inventarios;
using OpenPOS.Presentacion.Hotel;
using OpenPOS.Presentacion.Farmacia;
using OpenPOS.Presentacion.Minimarket;
using OpenPOS.Presentacion.Bolera;
using OpenPOS.Presentacion.Boleteria;
using OpenPOS.Presentacion.Restaurante;
using OpenPOS.Presentacion.REPORTES;
using OpenPOS.Presentacion.SunatForms;
using OpenPOS.Presentacion.Ventas;
using RestCsharp.Presentacion.Licencia;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Menu
{
    public partial class MenuPrincipal : UserControl
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }
        string lic;
        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            // Lenguaje "ébano + tarjetas": sidebar y cabecera como cromo oscuro,
            // visor como lienzo para que las páginas se lean como tarjetas claras.
            Theme.ChromeDark(panel1);
            Theme.ChromeDark(panel13);
            Theme.CanvasDark(this);
            Theme.CanvasDark(panelVisor);
            panelVisor.BackColor = Theme.ShellCanvas;
            panelbotones.Padding = new Padding(8);
            panelbotones.AutoScroll = true;
            DibujarBotones();
            validarLicencia();
        }
        private void validarLicencia()
        {
            var funcion = new Dusuarios();
            Panel panellicencia = new Panel();
            funcion.licenciasExtras(ref lic, ref panellicencia);
            if (lic == "NO APLICA")
            {
                btnLicencia.Visible = false;
                PanelLicencia.Visible = false;
            }
            else
            {
                lblestadoLicencia.Text = lic;
                if(lic.Contains("PROFESIONAL"))
                {
                    btnLicencia.Visible = false;
                }
                else
                {
                    btnLicencia.Visible = true;
                }
            }


        }
        private void DibujarBotones()
        {
            panelbotones.Controls.Clear();
            var botones = new string[] { "Vender", "Mesas", "Hotel", "Farmacia", "Minimarket", "Bolera", "Boleteria", "Fidelización", "SUNAT", "Configuraciones", "Reportes", "Inventarios", "Panel control", "Tema", "Lavanderías", "Pizzerías", "Tiendas Ropa", "Agencias Viaje", "Asesores", "Visor Cocina" };

            foreach (string boton in botones)
            {
                Button btn = new Button();
                btn.Text = boton.ToString();
                btn.BackgroundImageLayout = ImageLayout.Stretch;
                btn.BackColor = Color.FromArgb(29, 29, 29);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
                btn.FlatAppearance.MouseOverBackColor = Theme.NavButtonHover;
                btn.Size = new Size(168, 69);
                btn.Margin = new Padding(4);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                panelbotones.Controls.Add(btn);
                btn.Click += Btn_Click; ;

            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            string texto = ((Button)sender).Text;
            foreach (Control control in panelbotones.Controls)
            {
                if (control is Button)
                {
                    if (control.Text == texto)
                    {

                        control.BackgroundImage = Properties.Resources.naranja;
                    }
                    else
                    {
                        control.BackgroundImage = null;
                    }

                }
            }
            if (texto == "SUNAT")
            {
                Sunat();
            }
            else if (texto == "Mesas")
            {
                Mesas();
            }
            else if (texto == "Hotel")
            {
                Hotel();
            }
            else if (texto == "Farmacia")
            {
                Farmacia();
            }
            else if (texto == "Minimarket")
            {
                Minimarket();
            }
            else if (texto == "Bolera")
            {
                Bolera();
            }
            else if (texto == "Boleteria")
            {
                Boleteria();
            }
            else if (texto == "Fidelización")
            {
                Fidelizacion();
            }
            else if (texto == "Vender")
            {
                Vender();
            }
            else if (texto == "Configuraciones")
            {
                Configuraciones();
            }
            else if (texto == "Panel control")
            {
                Panelcontrol();
            }
            else if (texto == "Reportes")
            {
                Reportes();
            }
            else if (texto == "Inventarios")
            {
                Inventarios();
            }
            else if (texto == "Tema")
            {
                ToggleTheme();
            }
            else if (texto == "Lavanderías")
            {
                Lavanderias();
            }
            else if (texto == "Pizzerías")
            {
                Pizzerias();
            }
            else if (texto == "Tiendas Ropa")
            {
                TiendasRopa();
            }
            else if (texto == "Agencias Viaje")
            {
                AgenciasViaje();
            }
            else if (texto == "Asesores")
            {
                Asesores();
            }
            else if (texto == "Visor Cocina")
            {
                VisorCocina();
            }
        }

        private void ToggleTheme()
        {
            try
            {
                ThemeService.ToggleTheme();
                SerilogHelper.Logger?.Information("Tema alternado por usuario");
                MessageBox.Show($"Tema cambiado a: {ThemeService.CurrentMode}", "Tema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                SerilogHelper.Logger?.Error(ex, "Error al cambiar tema");
                MessageBox.Show("Error al cambiar tema: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Inventarios()
        {
            panelVisor.Controls.Clear();
            var ctl = new Menuinv();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Mesas()
        {
            panelVisor.Controls.Clear();
            var ctl = new MapaMesas();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Hotel()
        {
            panelVisor.Controls.Clear();
            var ctl = new PanelHabitaciones();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Farmacia()
        {
            panelVisor.Controls.Clear();
            var ctl = new FrmFarmacia();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Minimarket()
        {
            panelVisor.Controls.Clear();
            var ctl = new InventarioMini();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Bolera()
        {
            panelVisor.Controls.Clear();
            var ctl = new PanelCanchas();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Boleteria()
        {
            panelVisor.Controls.Clear();
            var ctl = new PanelBoleteria();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Fidelizacion()
        {
            panelVisor.Controls.Clear();
            var ctl = new ProgramaFidelizacion();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Lavanderias()
        {
            panelVisor.Controls.Clear();
            var ctl = new OpenPOS.Presentacion.Lavanderia.PanelLavanderia();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Pizzerias()
        {
            panelVisor.Controls.Clear();
            var ctl = new OpenPOS.Presentacion.Pizzeria.PanelPizzeria();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void TiendasRopa()
        {
            panelVisor.Controls.Clear();
            var ctl = new OpenPOS.Presentacion.RopaYCalzado.PanelRopa();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void AgenciasViaje()
        {
            panelVisor.Controls.Clear();
            var ctl = new OpenPOS.Presentacion.AgenciasViaje.PanelAgenciaViaje();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Asesores()
        {
            panelVisor.Controls.Clear();
            var ctl = new OpenPOS.Presentacion.Asesores.PanelAsesores();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Reportes()
        {
            panelVisor.Controls.Clear();
            var ctl = new MenuReportes();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Vender()
        {
            //string resultado = null;
            //var funcion = new Dmovicaja();
            //funcion.MostrarCierresdeCaja(ref resultado);
            //if (resultado == "Nuevo*****")
            //{
            //    Dispose();
            //    var frmCaja = new APERTURA_DE_CAJA();
            //    frmCaja.ShowDialog();
            //}
            //else if (resultado == "Aperturado")
            //{
            //    Puntodeventa();
            //}

            Puntodeventa();
        }
        private void Puntodeventa()
        {
            panelVisor.Controls.Clear();
            var ctl = new Puntodeventa();
            //ctl.Size = new Size(Width, Height);
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
            //ctl.BringToFront();
        }
        private void Panelcontrol()
        {
            panelVisor.Controls.Clear();
            var ctl = new Panelcontrol();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Sunat()
        {
            panelVisor.Controls.Clear();
            var ctl = new Smenusunat();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void Configuraciones()
        {
            panelVisor.Controls.Clear();
            var ctl = new MenuConfig();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }
        private void VisorCocina()
        {
            panelVisor.Controls.Clear();
            var ctl = new OpenPOS.Presentacion.Restaurante.PanelCocina();
            ctl.Dock = DockStyle.Fill;
            panelVisor.Controls.Add(ctl);
        }

        private void btnLicencia_Click(object sender, EventArgs e)
        {
            activarLic();
        }
        private void activarLic()
        {
            var ctl = new Licencias();
            ctl.btnCerrar.Visible = true;
            ctl.Size = new Size(Width, Height);
            this.Controls.Add(ctl);
            
            ctl.BringToFront();
        }
    }
}
