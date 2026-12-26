using OpenPOS.UI;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace OpenPOS.Presentacion.Lavanderia
{
    public partial class PanelLavanderia : UserControl
    {
        public PanelLavanderia()
        {
            InitializeComponent();
        }

        public PanelLavanderia(IContainer container) : this()
        {
            container.Addcomponents(this);
        }

        private void InitializeComponent()
        {
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.Name = "PanelLavanderia";
            this.Size = new System.Drawing.Size(630, 470);
        }
    }
}