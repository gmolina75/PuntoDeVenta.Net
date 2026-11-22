using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Hotel
{
    public partial class PanelHabitaciones : UserControl
    {
        private List<Habitacion> habitaciones = new List<Habitacion>();
        private int anchoHabitacion = 80;
        private int altoHabitacion = 60;
        private int margen = 15;

        public PanelHabitaciones()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            InitializeHabitaciones();
        }

        private void InitializeHabitaciones()
        {
            // Ejemplo: hotel de 4 pisos, 10 habitaciones cada piso
            int totalHabitaciones = 40;
            for (int i = 1; i <= totalHabitaciones; i++)
            {
                habitaciones.Add(new Habitacion
                {
                    Id = i,
                    Nombre = $"Hab {i}",
                    Numero = i,
                    Piso = (i - 1) / 10 + 1,
                    TipoHabitacionId = (i % 3 == 0) ? 3 : (i % 2 == 0) ? 2 : 1,
                    Estado = EstadoHabitacion.Disponible
                });
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            dibujarHabitaciones(e.Graphics);
        }

        private void dibujarHabitaciones(Graphics g)
        {
            int columnas = 10;
            int filas = 4;

            for (int i = 0; i < habitaciones.Count; i++)
            {
                int fila = i / columnas;
                int columna = i % columnas;

                int x = margen + columna * (anchoHabitacion + margen);
                int y = margen + fila * (altoHabitacion + margen);

                Habitacion hab = habitaciones[i];
                Color color = obtenerColorEstado(hab.Estado);

                using (Brush brush = new SolidBrush(color))
                using (Pen pen = new Pen(Color.Black, 2))
                {
                    g.FillRectangle(brush, x, y, anchoHabitacion, altoHabitacion);
                    g.DrawRectangle(pen, x, y, anchoHabitacion, altoHabitacion);

                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    string texto = $"{hab.Numero}";
                    if (hab.Estado == EstadoHabitacion.Ocupada)
                        texto += "*"; // Indicador de ocupada
                    g.DrawString(texto, Font, Brushes.White, new RectangleF(x, y, anchoHabitacion, altoHabitacion), sf);
                }
            }
        }

        private Color obtenerColorEstado(EstadoHabitacion estado)
        {
            switch (estado)
            {
                case EstadoHabitacion.Disponible: return Theme.Surface;
                case EstadoHabitacion.Ocupada: return Theme.Primary; // Azul
                case EstadoHabitacion.Reservada: return Color.Gold;
                case EstadoHabitacion.Limpieza: return Color.LightGray;
                case EstadoHabitacion.Mantenimiento: return Color.Red;
                case EstadoHabitacion.Cerrada: return Color.DarkGray;
                default: return Theme.Surface;
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            int columnas = 10;
            for (int i = 0; i < habitaciones.Count; i++)
            {
                int fila = i / columnas;
                int columna = i % columnas;

                int x = margen + columna * (anchoHabitacion + margen);
                int y = margen + fila * (altoHabitacion + margen);

                if (e.X >= x && e.X <= x + anchoHabitacion && e.Y >= y && e.Y <= y + altoHabitacion)
                {
                    Habitacion hab = habitaciones[i];
                    mostrarInformacionHabitacion(hab);
                    break;
                }
            }
        }

        private void mostrarInformacionHabitacion(Habitacion hab)
        {
            var frm = new Form();
            frm.Text = $"Habitación {hab.Numero}";
            frm.Size = new Size(350, 250);
            frm.StartPosition = FormStartPosition.CenterParent;

            var lblTipo = new Label { Text = $"Tipo: {hab.Tipo?.Nombre ?? "---"}", Location = new Point(20, 20) };
            var lblEstado = new Label { Text = $"Estado: {hab.Estado}", Location = new Point(20, 50) };
            var lblPiso = new Label { Text = $"Piso: {hab.Piso}", Location = new Point(20, 80) };

            var btnCheckIn = new Button { Text = "Realizar CheckIn", Location = new Point(20, 120), Size = new Size(120, 35) };
            var btnCheckOut = new Button { Text = "CheckOut", Location = new Point(150, 120), Size = new Size(120, 35) };

            btnCheckIn.Enabled = hab.Estado != EstadoHabitacion.Ocupada;
            btnCheckOut.Enabled = hab.Estado == EstadoHabitacion.Ocupada;

            btnCheckIn.Click += (s, e) => {
                // Simular check-in
                hab.Estado = EstadoHabitacion.Ocupada;
                Invalidate();
                DialogService.Show($"Check-in realizado para Habitación {hab.Numero}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frm.Close();
            };

            btnCheckOut.Click += (s, e) => {
                // Simular check-out
                hab.Estado = EstadoHabitacion.Limpieza;
                Invalidate();
                DialogService.Show($"Check-out realizado para Habitación {hab.Numero}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frm.Close();
            };

            frm.Controls.AddRange(new Control[] { lblTipo, lblEstado, lblPiso, btnCheckIn, btnCheckOut });
            frm.ShowDialog();
        }

        public void ActualizarEstado(int habitacionId, EstadoHabitacion estado)
        {
            var hab = habitaciones.FirstOrDefault(h => h.Id == habitacionId);
            if (hab != null)
            {
                hab.Estado = estado;
                Invalidate();
            }
        }
    }
}