using OpenPOS.UI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Farmacia
{
    public partial class FrmFarmacia : UserControl
    {
        private InventarioFarmacia inventario = new InventarioFarmacia();

        public FrmFarmacia()
        {
        }

        public InventarioFarmacia Inventario => inventario;

        public void Mostrar()
        {
            // Este método se llama desde el menú
            // Muestra el inventario y permite registrar ventas
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            // Implementar venta con verificación de lotes
        }
    }
}