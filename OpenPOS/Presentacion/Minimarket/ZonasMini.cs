using OpenPOS.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Minimarket
{
    public partial class ZonasMini : UserControl
    {
        private List<Zona> zonas = new List<Zona>();
        private int anchoZona = 150;
        private int altoZona = 200;
        private int margen = 20;

        public ZonasMini()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
        }

        public void CargarZonas(List<Zona> zonas)
        {
            this.zonas = zonas;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            dibujarZonas(e.Graphics);
        }

        private void dibujarZonas(Graphics g)
        {
            int columnas = 3;
            int filas = (int)Math.Ceiling((double)zonas.Count / columnas);

            for (int i = 0; i < zonas.Count; i++)
            {
                int fila = i / columnas;
                int columna = i % columnas;
                int x = margen + columna * (anchoZona + margen * 2);
                int y = margen + fila * (altoZona + margen * 2);

                Zona zona = zonas[i];

                using (Brush brush = new SolidBrush(Theme.Surface))
                using (Pen pen = new Pen(Color.Gold, 2))
                using (Font font = new Font("Segoe UI", 10, FontStyle.Bold))
                {
                    g.DrawRectangle(pen, x, y, anchoZona, altoZona);
                    g.FillRectangle(brush, x, y, anchoZona, altoZona);

                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(zona.Nombre, font, Brushes.Black, new RectangleF(x, y, anchoZona, 30), sf);

                    var productosOrdenados = zona.Productos.OrderByDescending(p => p.StockActual).ToList();
                    int totalProductos = productosOrdenados.Count;
                    int productosMostrados = Math.Min(5, totalProductos);

                    using (Font fontSmall = new Font("Segoe UI", 7))
                    {
                        for (int j = 0; j < productosMostrados; j++)
                        {
                            Color colorItem;
                            if (productosOrdenados[j].BajoStock)
                                colorItem = Color.Red;
                            else if (productosOrdenados[j].Reorden)
                                colorItem = Color.Orange;
                            else
                                colorItem = Color.Green;

                            using (Brush brushItem = new SolidBrush(colorItem))
                            {
                                g.FillRectangle(brushItem, x + 5, 40 + j * 30, 10, 20);
                                g.DrawString(productosOrdenados[j].Nombre.Substring(0, Math.Min(15, productosOrdenados[j].Nombre.Length)), fontSmall, Brushes.Black, new RectangleF(x + 15, y + 40 + j * 30, anchoZona - 20, 20), sf);
                            }
                        }
                    }
                }
            }
        }

        public Dictionary<string, List<ProductoMini>> ObtenerProductosPorZona()
        {
            var resultado = new Dictionary<string, List<ProductoMini>>();
            foreach (var zona in zonas)
            {
                resultado[zona.Nombre] = zona.Productos;
            }
            return resultado;
        }
    }
}