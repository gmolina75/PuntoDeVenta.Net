using System;
using System.Windows.Forms;
using OpenPOS.UI;
using OpenPOS.Servicios.Helpers;

namespace OpenPOS.Presentacion.Configuraciones
{
    public partial class ConfiguracionSri : UserControl
    {
        public ConfiguracionSri()
        {
            InitializeComponent();
            cargarDatosGuardados();
        }

        private void btnCargarCertificado_Click(object sender, EventArgs e)
        {
            using (var openFile = new OpenFileDialog())
            {
                openFile.Filter = "Archivo PFX (*.pfx)|*.pfx|All Files|*.*";
                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    txtCertificado.Text = openFile.FileName;
                    var cert = new System.Security.Cryptography.X509Certificates.X509Certificate2(openFile.FileName);
                    lblCertInfo.Text = $"Emisor: {cert.Issuer}, Válido hasta: {cert.NotAfter:yyyy-MM-dd}";
                }
            }
        }

        private void cargarDatosGuardados()
        {
            txtCertificado.Text = Properties.Settings.Default.SriCertificadoPath;
            txtContrasena.Text = CredentialHelper.Decrypt(Properties.Settings.Default.SriContrasena);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!System.IO.File.Exists(txtCertificado.Text))
            {
                DialogService.Show("Seleccione un certificado válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Properties.Settings.Default.SriCertificadoPath = txtCertificado.Text;
            // Encriptar contraseña usando DPAPI antes de guardar
            Properties.Settings.Default.SriContrasena = CredentialHelper.Encrypt(txtContrasena.Text);
            Properties.Settings.Default.Save();
            DialogService.Show("Configuración SRI guardada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Obtiene la contraseña SRI desencriptada.
        /// </summary>
        public string ObtenerContrasenaSri()
        {
            return CredentialHelper.Decrypt(Properties.Settings.Default.SriContrasena);
        }
    }
}
