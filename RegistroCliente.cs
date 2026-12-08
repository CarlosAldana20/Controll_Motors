using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LoginTallerMotos
{
    public class RegistroCliente : Form
    {
        private readonly string cadenaConexionRegistro;
        public string UsuarioCreado { get; private set; } = "";

        private Panel panelPaso1;
        private Panel panelPaso2;

        // Paso 1 - Izquierda: Datos Personales
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtDireccion;

        // Paso 1 - Derecha: Datos de la Moto
        private TextBox txtPlaca;
        private ComboBox cmbMarca;
        private TextBox txtModelo;
        private TextBox txtAnio;
        private TextBox txtColor;

        // Paso 2 - Credenciales
        private Label lblResumenCliente;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private TextBox txtConfirmar;
        private CheckBox chkMostrarPass;

        public RegistroCliente(string conexionRegistro)
        {
            this.cadenaConexionRegistro = conexionRegistro;
            InicializarInterfaz();
        }

        private void InicializarInterfaz()
        {
            this.Text = "Registro de Cliente y Motocicleta - CONTROLL MOTORS";
            this.Size = new Size(820, 520);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(24, 26, 32);
            this.ForeColor = Color.White;

            ConstruirPaso1();
            ConstruirPaso2();

            this.Controls.Add(panelPaso1);
            this.Controls.Add(panelPaso2);

            panelPaso1.Visible = true;
            panelPaso2.Visible = false;
        }

        private void ConstruirPaso1()
        {
            panelPaso1 = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 26, 32)
            };

            Label lblTitulo = new Label
            {
                Text = "REGISTRO DE NUEVO CLIENTE",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(248, 250, 252),
                Location = new Point(28, 18),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Paso 1 de 2 — Completa tus datos personales y los de tu motocicleta",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(30, 50),
                AutoSize = true
            };

            // IZQUIERDA: DATOS PERSONALES
            Panel cardPersonales = new Panel
            {
                BackColor = Color.FromArgb(31, 34, 42),
                Location = new Point(28, 86),
                Size = new Size(365, 315)
            };

            Label lblSec1 = new Label
            {
                Text = "1. DATOS PERSONALES",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(59, 130, 246),
                Location = new Point(18, 16),
                AutoSize = true
            };

            cardPersonales.Controls.Add(lblSec1);
            cardPersonales.Controls.Add(CrearEtiqueta("Nombre completo:", 18, 54));
            txtNombre = CrearCajaTexto(18, 76, 328);
            cardPersonales.Controls.Add(txtNombre);

            cardPersonales.Controls.Add(CrearEtiqueta("Teléfono:", 18, 122));
            txtTelefono = CrearCajaTexto(18, 144, 328);
            cardPersonales.Controls.Add(txtTelefono);

            cardPersonales.Controls.Add(CrearEtiqueta("Dirección:", 18, 190));
            txtDireccion = CrearCajaTexto(18, 212, 328);
            txtDireccion.Multiline = true;
            txtDireccion.Height = 68;
            cardPersonales.Controls.Add(txtDireccion);

            // DERECHA: DATOS DE LA MOTOCICLETA
            Panel cardMoto = new Panel
            {
                BackColor = Color.FromArgb(31, 34, 42),
                Location = new Point(411, 86),
                Size = new Size(365, 315)
            };

            Label lblSec2 = new Label
            {
                Text = "2. DATOS DE LA MOTOCICLETA",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(16, 185, 129),
                Location = new Point(18, 16),
                AutoSize = true
            };
            cardMoto.Controls.Add(lblSec2);

            cardMoto.Controls.Add(CrearEtiqueta("Placa:", 18, 54));
            txtPlaca = CrearCajaTexto(18, 76, 155);
            txtPlaca.CharacterCasing = CharacterCasing.Upper;
            cardMoto.Controls.Add(txtPlaca);

            cardMoto.Controls.Add(CrearEtiqueta("Año:", 190, 54));
            txtAnio = CrearCajaTexto(190, 76, 156);
            txtAnio.MaxLength = 4;
            cardMoto.Controls.Add(txtAnio);

            cardMoto.Controls.Add(CrearEtiqueta("Marca:", 18, 122));
            cmbMarca = new ComboBox
            {
                Location = new Point(18, 144),
                Size = new Size(328, 28),
                Font = new Font("Segoe UI", 10.5F),
                BackColor = Color.FromArgb(24, 26, 32),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbMarca.Items.AddRange(new object[]
            {
                "Italika", "Yamaha", "Vento", "Honda", "CFMOTO",
                "KTM", "Kawasaki", "Suzuki", "BMW", "Ducati",
                "Benelli", "Triumph", "Royal Enfield", "Bajaj"
            });
            cardMoto.Controls.Add(cmbMarca);

            cardMoto.Controls.Add(CrearEtiqueta("Modelo:", 18, 190));
            txtModelo = CrearCajaTexto(18, 212, 165);
            cardMoto.Controls.Add(txtModelo);

            cardMoto.Controls.Add(CrearEtiqueta("Color:", 195, 190));
            txtColor = CrearCajaTexto(195, 212, 151);
            cardMoto.Controls.Add(txtColor);

            Button btnCancelar1 = CrearBoton("Cancelar", Color.FromArgb(51, 65, 85), 485, 420, 120);
            btnCancelar1.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            Button btnSiguiente = CrearBoton("Siguiente  →", Color.FromArgb(37, 99, 235), 616, 420, 160);
            btnSiguiente.Click += BtnSiguiente_Click;

            panelPaso1.Controls.Add(lblTitulo);
            panelPaso1.Controls.Add(lblSub);
            panelPaso1.Controls.Add(cardPersonales);
            panelPaso1.Controls.Add(cardMoto);
            panelPaso1.Controls.Add(btnCancelar1);
            panelPaso1.Controls.Add(btnSiguiente);
        }

        private void ConstruirPaso2()
        {
            panelPaso2 = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 26, 32)
            };

            Label lblTitulo2 = new Label
            {
                Text = "CREAR USUARIO Y CONTRASEÑA",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(248, 250, 252),
                Location = new Point(28, 18),
                AutoSize = true
            };

            Label lblSub2 = new Label
            {
                Text = "Paso 2 de 2 — Con estos datos iniciarás sesión para consultar la trazabilidad de tu moto",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(30, 50),
                AutoSize = true
            };

            Panel cardCredenciales = new Panel
            {
                BackColor = Color.FromArgb(31, 34, 42),
                Location = new Point(160, 92),
                Size = new Size(490, 305)
            };

            lblResumenCliente = new Label
            {
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(147, 197, 253),
                Location = new Point(24, 18),
                Size = new Size(442, 36)
            };
            cardCredenciales.Controls.Add(lblResumenCliente);

            cardCredenciales.Controls.Add(CrearEtiqueta("Nombre de usuario (sin espacios):", 24, 66));
            txtUsuario = CrearCajaTexto(24, 88, 442);
            cardCredenciales.Controls.Add(txtUsuario);

            cardCredenciales.Controls.Add(CrearEtiqueta("Contraseña:", 24, 134));
            txtContrasena = CrearCajaTexto(24, 156, 442);
            txtContrasena.UseSystemPasswordChar = true;
            cardCredenciales.Controls.Add(txtContrasena);

            cardCredenciales.Controls.Add(CrearEtiqueta("Confirmar contraseña:", 24, 202));
            txtConfirmar = CrearCajaTexto(24, 224, 442);
            txtConfirmar.UseSystemPasswordChar = true;
            cardCredenciales.Controls.Add(txtConfirmar);

            chkMostrarPass = new CheckBox
            {
                Text = "Mostrar contraseñas",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(24, 264),
                AutoSize = true
            };
            chkMostrarPass.CheckedChanged += (s, e) =>
            {
                bool mostrar = chkMostrarPass.Checked;
                txtContrasena.UseSystemPasswordChar = !mostrar;
                txtConfirmar.UseSystemPasswordChar = !mostrar;
            };
            cardCredenciales.Controls.Add(chkMostrarPass);

            Button btnVolver = CrearBoton("←  Volver", Color.FromArgb(51, 65, 85), 160, 418, 130);
            btnVolver.Click += (s, e) =>
            {
                panelPaso2.Visible = false;
                panelPaso1.Visible = true;
            };

            Button btnFinalizar = CrearBoton("Finalizar Registro", Color.FromArgb(5, 150, 105), 460, 418, 190);
            btnFinalizar.Click += BtnFinalizar_Click;

            panelPaso2.Controls.Add(lblTitulo2);
            panelPaso2.Controls.Add(lblSub2);
            panelPaso2.Controls.Add(cardCredenciales);
            panelPaso2.Controls.Add(btnVolver);
            panelPaso2.Controls.Add(btnFinalizar);
        }

        private void BtnSiguiente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtDireccion.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(cmbMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(txtAnio.Text) ||
                string.IsNullOrWhiteSpace(txtColor.Text))
            {
                MessageBox.Show("Completa todos los datos personales y de la motocicleta antes de continuar.",
                    "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAnio.Text.Trim(), out int anio) || anio < 1970 || anio > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Ingresa un año válido para la motocicleta (ejemplo: 2024).",
                    "Año inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnio.Focus();
                return;
            }

            lblResumenCliente.Text = $"Cliente: {txtNombre.Text.Trim()}   |   Moto: {cmbMarca.Text.Trim()} {txtModelo.Text.Trim()} ({txtPlaca.Text.Trim()})";
            panelPaso1.Visible = false;
            panelPaso2.Visible = true;
            txtUsuario.Focus();
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string pass = txtContrasena.Text;
            string confirmar = txtConfirmar.Text;

            if (string.IsNullOrWhiteSpace(usuario) || usuario.Contains(" "))
            {
                MessageBox.Show("Escribe un nombre de usuario válido sin espacios.",
                    "Usuario inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(pass) || pass.Length < 4)
            {
                MessageBox.Show("La contraseña debe tener al menos 4 caracteres.",
                    "Contraseña corta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return;
            }

            if (pass != confirmar)
            {
                MessageBox.Show("Las contraseñas no coinciden.",
                    "Verifica tu contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmar.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cadenaConexionRegistro))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.sp_RegistrarClienteCompleto", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                        cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                        cmd.Parameters.AddWithValue("@placa", txtPlaca.Text.Trim());
                        cmd.Parameters.AddWithValue("@marca", cmbMarca.Text.Trim());
                        cmd.Parameters.AddWithValue("@modelo", txtModelo.Text.Trim());
                        cmd.Parameters.AddWithValue("@anio", int.Parse(txtAnio.Text.Trim()));
                        cmd.Parameters.AddWithValue("@color", txtColor.Text.Trim());
                        cmd.Parameters.AddWithValue("@usuario", usuario);
                        cmd.Parameters.AddWithValue("@contrasena", pass);

                        cmd.ExecuteNonQuery();
                    }
                }

                this.UsuarioCreado = usuario;
                MessageBox.Show($"¡Registro exitoso!\n\nTu usuario es: {usuario}\nYa puedes iniciar sesión para ver la trazabilidad de tu motocicleta.",
                    "Cuenta creada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo completar el registro:\n" + ex.Message,
                    "Error en base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Label CrearEtiqueta(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(x, y),
                AutoSize = true
            };
        }

        private TextBox CrearCajaTexto(int x, int y, int ancho)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(ancho, 28),
                Font = new Font("Segoe UI", 10.5F),
                BackColor = Color.FromArgb(24, 26, 32),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private Button CrearBoton(string texto, Color fondo, int x, int y, int ancho)
        {
            Button btn = new Button
            {
                Text = texto,
                BackColor = fondo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(x, y),
                Size = new Size(ancho, 40),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}