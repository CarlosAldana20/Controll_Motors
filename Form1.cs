using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace LoginTallerMotos
{
    public partial class Form1 : Form
    {
        private const string IpServidorSql = "192.168.64.1,1433";

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);

        private bool contrasenaVisible = false;

        public Form1()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
            ConfigurarOjoContrasena();
            this.AcceptButton = button1;

        }

        private void ConfigurarOjoContrasena()
        {
            IconButton btnOjo = new IconButton
            {
                IconChar = IconChar.Eye,
                IconColor = Color.FromArgb(148, 163, 184),
                IconSize = 18,
                FlatStyle = FlatStyle.Flat,
                BackColor = textBox2.BackColor,
                Dock = DockStyle.Right,
                Width = 34,
                Padding = new Padding(0),
                Margin = new Padding(0),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnOjo.FlatAppearance.BorderSize = 0;
            btnOjo.FlatAppearance.MouseOverBackColor = textBox2.BackColor;
            btnOjo.FlatAppearance.MouseDownBackColor = textBox2.BackColor;

            btnOjo.MouseEnter += (s, e) => btnOjo.IconColor = Color.FromArgb(96, 165, 250);
            btnOjo.MouseLeave += (s, e) => btnOjo.IconColor = Color.FromArgb(148, 163, 184);
            btnOjo.Click += (s, e) =>
            {
                contrasenaVisible = !contrasenaVisible;
                textBox2.UseSystemPasswordChar = !contrasenaVisible;
                btnOjo.IconChar = contrasenaVisible ? IconChar.EyeSlash : IconChar.Eye;
                textBox2.Focus();
                textBox2.SelectionStart = textBox2.Text.Length;
            };

            textBox2.Controls.Add(btnOjo);
            Action margen = () => SendMessage(textBox2.Handle, 0x00D3, (IntPtr)2, (IntPtr)(btnOjo.Width << 16));
            if (textBox2.IsHandleCreated) margen();
            textBox2.HandleCreated += (s, e) => margen();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string csReg = $@"Data Source={IpServidorSql};Initial Catalog=dbTallerMoto;User ID=usrRegistro;Password=Registro_CM_2026!;Encrypt=True;TrustServerCertificate=True;";
            using (RegistroCliente reg = new RegistroCliente(csReg))
            {
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    textBox1.Text = reg.UsuarioCreado;
                    textBox2.Clear();
                    textBox2.Focus();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Por favor, ingresa usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cs = $@"Data Source={IpServidorSql};Initial Catalog=dbTallerMoto;User ID={textBox1.Text.Trim()};Password={textBox2.Text};Encrypt=True;TrustServerCertificate=True;";

            try
            {
                string rol;
                using (SqlConnection cn = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerRolUsuario", cn))
                {
                    cn.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    rol = cmd.ExecuteScalar()?.ToString() ?? "";
                }

                Form panel = null;
                if (rol == "usrAdmin") panel = new Admin(cs);
                else if (rol == "usrEmpleado") panel = new Empleado(cs);
                else if (rol == "usrCliente") panel = new Cliente(cs);

                if (panel == null)
                {
                    MessageBox.Show($"Tu usuario no tiene un rol asignado ({rol}).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show($"¡Bienvenido!\nEl sistema ha detectado tu rol como: {rol}", "Conexión Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                panel.FormClosed += (s, args) => Application.Exit();
                panel.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 18456)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox2.Clear();
                    textBox2.Focus();
                }
                else
                {
                    MessageBox.Show("No se pudo conectar con el servidor:\n" + ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button8_Click(object sender, EventArgs e) => Application.Exit();
        private void Form1_Load(object sender, EventArgs e) { }
        private void Form1_Load_1(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
        private void picLogosMarcas_Click(object sender, EventArgs e) { }
        private void picLogoTec_Click(object sender, EventArgs e) { }
        private void picLogoCarrera_Click(object sender, EventArgs e) { }
        private void panelDerecho_Paint(object sender, PaintEventArgs e) { }

        private void panelIzquierdo_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}