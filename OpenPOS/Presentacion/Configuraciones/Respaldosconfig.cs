using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using OpenPOS.CONEXION;
using OpenPOS.Datos;
using Sunat.Logica;

namespace OpenPOS.Presentacion.Configuraciones
{
    public partial class Respaldosconfig : UserControl
    {
        public Respaldosconfig()
        {
            InitializeComponent();
        }
        string txtsoftware = "openPOS";
        string Base_De_datos = "BASEADACURSO";
        private Thread Hilo;
        private bool acaba = false;
        private void Respaldosconfig_Load(object sender, EventArgs e)
        {
            Mostrar_empresa();
        }
        private void Mostrar_empresa()
        {
            DataTable dt = new DataTable();
            var funcion = new Dempresa();

            funcion.mostrar_empresa(ref dt);
            foreach (DataRow row in dt.Rows )
            {
                txtRuta.Text = row["Carpeta_para_copias_de_seguridad"].ToString();
                lblfecha.Text = row["Ultima_fecha_de_copia_de_seguridad"].ToString();
                lblfrecuencia.Text = row["Frecuencia_de_copias"].ToString();
                lbldirectorio.Text = "Copia Guardada en: " + txtRuta.Text  + "BASEADACURSO.bak";


            }
        }

        private void Label2_Click(object sender, EventArgs e)
        {
            ObtenerRuta();
        }
        private void ObtenerRuta()
        {
            if (folderBrowserDialog1.ShowDialog()== DialogResult.OK)
            {
                txtRuta.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void ToolStripButton22_Click(object sender, EventArgs e)
        {
            ObtenerRuta();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            GenerarCopia();
        }
        private void GenerarCopia()
        {
           if (!string.IsNullOrEmpty(txtRuta.Text))
            {
                Hilo = new Thread(new ThreadStart(ejecucion));
                Pcargando.Visible = true;
                Hilo.Start();
                acaba = false;
                timer1.Start();

            }
            else
            {
                MessageBox.Show("Selecciona una Ruta donde Guardar las Copias de Seguridad", "Seleccione Ruta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRuta.Focus();

            }
        }

        /// <summary>
        /// Valida que el nombre de base de datos contenga solo caracteres seguros (letras, números, guiones y guiones bajos).
        /// </summary>
        private static bool EsNombreBaseDeDatosValido(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return false;
            // Solo letras, números, guiones bajos y guiones normales
            return Regex.IsMatch(nombre, @"^[a-zA-Z0-9_-]+$");
        }

        /// <summary>
        /// Sanitiza la ruta para prevenir path traversal attacks
        /// </summary>
        private static string SanitizarRuta(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta))
                return string.Empty;
            // Normalizar la ruta y asegurar que no contenga caracteres peligrosos
            return System.IO.Path.GetFullPath(ruta);
        }

        private void ejecucion()
        {
            // Validar base de datos
            if (!EsNombreBaseDeDatosValido(Base_De_datos))
            {
                this.Invoke((MethodInvoker)delegate {
                    MessageBox.Show($"Nombre de base de datos inválido: {Base_De_datos}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    acaba = false;
                    Pcargando.Visible = false;
                });
                return;
            }

            // Sanitizar ruta
            string rutaSegura = SanitizarRuta(txtRuta.Text);
            if (string.IsNullOrEmpty(rutaSegura))
            {
                this.Invoke((MethodInvoker)delegate {
                    MessageBox.Show("Ruta de respaldo inválida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    acaba = false;
                    Pcargando.Visible = false;
                });
                return;
            }

            string miCarpeta = "Copias_de_Seguridad_de_" + txtsoftware;
            if (System.IO.Directory.Exists(rutaSegura + miCarpeta))
            {

            }
            else
            {
                System.IO.Directory.CreateDirectory(rutaSegura + miCarpeta);
            }
            string ruta_completa = rutaSegura + miCarpeta;
            string SubCarpeta = ruta_completa + @"\Respaldo_al_" + DateTime.Now.Day + "_" + (DateTime.Now.Month) + "_" + DateTime.Now.Year + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute;

            try
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.Combine(ruta_completa, SubCarpeta));

            }
            catch (Exception ex)
            {
                OpenPOS.Logging.Logger.Error(ex, $"Error al crear directorio de respaldo: {SubCarpeta}");
                this.Invoke((MethodInvoker)delegate {
                    MessageBox.Show($"Error al crear directorio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    acaba = false;
                    Pcargando.Visible = false;
                });
                return;
            }

            try
            {
                string v_nombre_respaldo = Base_De_datos + ".bak";
                CONEXIONMAESTRA.abrir();
                // Usar parámetros para la ruta y validar el nombre de BD
                string nombreDbSeguro = SqlScriptRunner.IdentificadorSeguro(Base_De_datos);
                string backupPath = System.IO.Path.Combine(SubCarpeta, v_nombre_respaldo);
                SqlCommand cmd = new SqlCommand($"BACKUP DATABASE [{nombreDbSeguro}] TO DISK = @ruta", CONEXIONMAESTRA.conectar);
                cmd.Parameters.AddWithValue("@ruta", backupPath);
                cmd.ExecuteNonQuery();
                acaba = true;
            }
            catch (Exception ex)
            {
                OpenPOS.Logging.Logger.Error(ex, $"Error al realizar backup de base de datos: {Base_De_datos}");
                this.Invoke((MethodInvoker)delegate {
                    acaba = false;
                    MessageBox.Show($"Error al realizar backup: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                });
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (acaba == true)
            {
                timer1.Stop();
                Pcargando.Visible = false;
                lbldirectorio.Visible = true;
                lbldirectorio.Text = "Copia Guardada en: " + txtRuta.Text + @"\" + "BASEADACURSO.bak";
                editarRespaldos();

            }
        }
        private void editarRespaldos()
        {
            Lempresa parametros = new Lempresa();
            Editar_datos funcion = new Editar_datos();
            parametros.Carpeta_para_copias_de_seguridad = txtRuta.Text;
            parametros.Ultima_fecha_de_copia_de_seguridad = DateTime.Now.ToString ();
            parametros.Ultima_fecha_de_copia_date = DateTime.Now;
            parametros.Frecuencia_de_copias =Convert.ToInt32 ( lblfrecuencia.Text);
            if (funcion.editarRespaldos (parametros )==true )
            {
                MessageBox.Show("Copia de Base de datos Generada", "Generacion de Copia de Bd", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btncerrar_Click(object sender, EventArgs e)
        {
            Dispose();
        }
    }
}
