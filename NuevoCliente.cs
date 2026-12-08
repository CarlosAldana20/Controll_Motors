using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginTallerMotos
{
    public partial class NuevoCliente : Form
    {
        // 1. Variable para guardar la conexión de la base de datos
        private string conexionActiva;

        // 2. Recibimos la conexión desde el Panel Principal
        public NuevoCliente(string conexion)
        {
            InitializeComponent();
            this.conexionActiva = conexion;
        }

        // Evento vacío de la caja de texto (lo dejamos por si el diseño ya lo enlazó)
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        // 3. Este es el evento que tu diseño enlazó a tu botón de guardar
        private void button1_Click_1(object sender, EventArgs e)
        {
            // Validamos que el usuario no deje campos en blanco
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Por favor, llena todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Usamos la conexión para conectarnos de forma segura
            using (SqlConnection conexion = new SqlConnection(conexionActiva))
            {
                try
                {
                    conexion.Open();

                    // Instrucción SQL para insertar con @parametros por seguridad
                    string query = "INSERT INTO dbo.tbCliente (nombre, direccion, telefono) VALUES (@nombre, @direccion, @telefono)";

                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        // Enlazamos lo que escribiste en las cajas de texto con los @parametros
                        comando.Parameters.AddWithValue("@nombre", textBox1.Text);
                        comando.Parameters.AddWithValue("@direccion", textBox2.Text);
                        comando.Parameters.AddWithValue("@telefono", textBox3.Text);

                        // Damos la orden de ejecutar el comando
                        comando.ExecuteNonQuery();

                        // Avisamos que se guardó bien
                        MessageBox.Show("Cliente guardado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cerramos esta ventanita automáticamente para regresar a la tabla principal
                        this.Close();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error al guardar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}